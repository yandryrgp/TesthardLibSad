\# Historial de Cambios



Todos los cambios notables en este proyecto se documentarán en este archivo.



El formato está basado en \[Keep a Changelog](https://keepachangelog.com/es-ES/1.0.0/),

y este proyecto adhiere a \[Versionado Semántico](https://semver.org/lang/es/).



\## \[2.0.0] - 2025-12-26



\### 🚀 (Added)

\- Rediseño de la librería orientado al concepto sad\_context\_ptr. Todas las operaciones relacionadas al SAD se encapsulan en los objetos de este tipo.



\## \[2.3.1] - 2026-01-06



\### 🚀 (Added)

\- Se agregan las funciones para gestionar la ocurrencia de cambios de valores de las piezas basados en safe-poolling en vez de callbacks:

 	- sad\_set\_change\_behavior

 	- sad\_get\_change\_behavior,

 	- sad\_pop\_last\_piece\_change).



\### Fixed

\- Se corrige error de devolución del nuevo valor que se establece a una pieza, antes se devolvía el valor actual del bloque en la función distpatc16BitsBlockChange.



\## \[2.3.2] - 2026-01-08



\### 🚀 (Added)

\- Se incluye blockIndex, pieceIndex a sad\_piece\_change\_event.



\## \[2.6.2] - 2026-01-09



\### 🚀 (Added)

\- Se agrega SAD\_NOT\_ERROR a sad.h



\###  (Changed)

\- Se modifica a \_\_cdecl el sad\_on\_piece\_change\_callback, antes estaba \_\_stdcall



\### 🚀 (Added)

\- Se agrega el modo SAD\_CB\_NOTHING para no hacer nada cuando una pieza cambie de valor



\## \[2.7.2] - 2026-01-11



\### 🚀 (Added)

\- Mecanismo de hacer TCP streaming por cada cambio en alguna pieza. Esto incluye las funciones sad\_enable\_tcp\_change\_streaming y sad\_is\_tcp\_change\_streaming\_enabled.



\## \[2.8.2] - 2026-01-12



\### 🚀 (Added)

\- Funcion sad\_get\_piece\_type para devolver el tipo asociado a una pieza.

