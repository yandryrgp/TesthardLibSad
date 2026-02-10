using Simpro;
using System;
using System.Threading;
using TestHardLibSad;
using static Simpro.Sad;
using static TestHardLibSad.Views.ConfigViews;

/// <summary>
/// Clase central de acceso a la librería SAD (electrónica)
/// Maneja base de datos, conexión y comunicación
/// </summary>
public class SAD
{
    // =====================================================
    // CONFIGURACIÓN DE CONEXIÓN
    // =====================================================

    /// <summary>Puerto COM (si se usa conexión serial)</summary>
    public string COM;

    /// <summary>Velocidad del puerto COM</summary>
    public int RATE;

    /// <summary>Ruta del archivo HRL</summary>
    public string db_HRL;

    /// <summary>Ruta del archivo GHT</summary>
    public string db_GHT;

    /// <summary>Tipo de conexión (COM o TCP)</summary>
    public typeConnection typeConnection;

    /// <summary>IP del SAD (modo TCP)</summary>
    public string ipSad;

    /// <summary>Puerto TCP del SAD</summary>
    public int portSad;

    // =====================================================
    // OBJETOS INTERNOS SAD
    // =====================================================

    /// <summary>Base de datos SAD cargada</summary>
    public DataBase db;

    /// <summary>Dispositivo serie</summary>
    public SerialDevice serial;

    /// <summary>Dispositivo TCP</summary>
    public TcpDevice tcp;

    /// <summary>Instancia principal de la librería Simpro.Sad</summary>
    public Simpro.Sad sad;

    // =====================================================
    // SINGLETON
    // =====================================================

    private static SAD inst = null;

    /// <summary>
    /// Instancia única del controlador SAD
    /// </summary>
    public static SAD Instance
    {
        get
        {
            if (inst == null)
                inst = new SAD();

            return inst;
        }
    }

    // =====================================================
    // INICIALIZACIÓN BASE DE DATOS
    // =====================================================

    /// <summary>
    /// Inicializa la base de datos SAD (HRL + GHT)
    /// No establece conexión física
    /// </summary>
    /// <returns>true si la DB cargó correctamente</returns>
    public bool GetDB()
    {
        sad = new Simpro.Sad();
        db = new DataBase();

        serial = new SerialDevice();
        tcp = new TcpDevice();

        return db.Open(db_HRL, db_GHT);
    }

    // =====================================================
    // CONEXIÓN SAD
    // =====================================================

    /// <summary>
    /// Establece conexión con SAD según el tipo configurado
    /// </summary>
    /// <returns>true si la conexión fue exitosa</returns>
    public bool SadConnect()
    {
        switch (Configuracion.Instance.connectionType)
        {
            case "COM":
                return ConnectSerial();

            case "TCP":
                return ConnectTcp();

            default:
                return false;
        }
    }


    // =====================================================
    // CONEXIÓN SERIAL
    // =====================================================

    private bool ConnectSerial()
    {
        if (!serial.Open(COM, RATE))
            return false;

        return InitSadConnection(serial);
    }

    // =====================================================
    // CONEXIÓN TCP
    // =====================================================

    private bool ConnectTcp()
    {
        ipSad = Configuracion.Instance.ipSad;
        portSad = Int32.Parse(Configuracion.Instance.portSad);

        if (!tcp.Connect(ipSad, (short)portSad))
            return false;

        return InitSadConnection(tcp); // SAD sigue inicializando con serial
    }

    // =====================================================
    // INICIALIZACIÓN COMÚN SAD
    // =====================================================

    /// <summary>
    /// Inicializa SAD, realiza handshake y configura permisos
    /// </summary>
    private bool InitSadConnection(IODevice device)
    {
        if (sad.Init(db, device) != 0)
            return false;

        const int maxAttempts = 3;
        int attempts = 0;

        // Intentos de conexión
        do
        {
            sad.Connect(3);
        }
        while (!sad.IsConnected() && attempts++ < maxAttempts);

        if (!sad.IsConnected())
            return false;

        // Permisos y comportamiento
        sad.SetPermission(Sad.Permission.AllowACK);
        sad.SetPermission(Sad.Permission.AllowAll);
        sad.ChangesBehavior = Behavior.Nothing;

        Thread.Sleep(500);

        // Activar streaming
        sad.TcpStreaming = true;

        // sad.sync

        return true;
    }
}
