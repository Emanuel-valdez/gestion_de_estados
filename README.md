 Sistema de Gestión de Solicitudes

Materia: Programación Básica

Profesor: Ing. Gamaliel Reyes del Carmen

Estudiante: Emanuel Valdez

Matricula: 2024-0820

Universidad Central del Este (UCE)

---

 Descripción del proyecto

Este programa es una aplicación de consola hecha en C# que sirve para gestionar
solicitudes de clientes en una empresa de servicios tecnológicos. El problema que
resuelve es que antes los estados de las solicitudes se escribian como texto libre
lo que causaba errores como escribir "pendiente" de distintas formas o poner estados
que no existian. Con este sistema eso ya no puede pasar porque los estados estan
definidos de forma fija usando un enumerador.

El programa permite registrar solicitudes nuevas, ver todas las que hay, cambiarle
el estado a una y buscar una por su ID.

---

 ¿Que es un enum y como se uso en este proyecto?

Un enum (enumerador) es una forma de definir un conjunto de valores fijos en C#.
En vez de usar cualquier texto para representar algo, con el enum solo puedes usar
los valores que ya estan definidos, lo que evita errores.

En este proyecto se creo el siguiente enum:

enum EstadoSolicitud
{
    Pendiente,
    EnProceso,
    Completada,
    Cancelada
}

Esto significa que una solicitud solo puede tener uno de esos 4 estados.
No se puede escribir "pendient" o "completdo" por error porque el compilador
no lo permite. En la clase Solicitud la propiedad Estado es de tipo EstadoSolicitud,
entonces cuando se quiere cambiar el estado hay que elegir entre las opciones del
enum, no escribir texto libre.

Ejemplo de como se asigna:

encontrada.Estado = EstadoSolicitud.EnProceso;

Y cuando se muestra en pantalla C# convierte el valor del enum a texto
automaticamente, por eso se ve asi:

Estado: EnProceso

---

 Funciones del sistema

1. Registrar solicitud: pide nombre del cliente y descripcion, le asigna un ID
   automatico y la guarda con estado Pendiente por defecto.

2. Ver todas las solicitudes: muestra la lista completa de solicitudes registradas.

3. Cambiar estado: busca una solicitud por ID y permite cambiarle el estado
   usando las opciones del enum.

4. Buscar por ID: muestra la informacion de una solicitud especifica.

---
Capturas del programa en ejecucion

<img width="862" height="441" alt="Captura de pantalla 2026-04-18 201901" src="https://github.com/user-attachments/assets/d81cc134-e143-46f8-8ce3-cb0a7da5727c" />

<img width="860" height="421" alt="Captura de pantalla 2026-04-18 202213" src="https://github.com/user-attachments/assets/01b79997-ede7-43a0-a72f-94f4e5e1df3a" />

<img width="865" height="285" alt="Captura de pantalla 2026-04-18 202228" src="https://github.com/user-attachments/assets/9744208e-7117-495f-8f19-f37745560d2c" />

<img width="856" height="224" alt="Captura de pantalla 2026-04-18 202121" src="https://github.com/user-attachments/assets/8f3b078f-736f-4087-ae1c-139ca3192df9" />

<img width="806" height="223" alt="Captura de pantalla 2026-04-18 202354" src="https://github.com/user-attachments/assets/a0446a39-b5c7-4483-8584-82d4909b1f3c" />

<img width="853" height="164" alt="Captura de pantalla 2026-04-18 202434" src="https://github.com/user-attachments/assets/bcc4cb3f-851e-412b-8397-f5f651e28a76" />

<img width="852" height="341" alt="Captura de pantalla 2026-04-18 202459" src="https://github.com/user-attachments/assets/82677967-8388-4525-ba65-4587e11ad465" />

<img width="864" height="236" alt="Captura de pantalla 2026-04-18 202534" src="https://github.com/user-attachments/assets/95633b14-81b6-4a17-8fb9-a60c459081b6" />

<img width="866" height="180" alt="Captura de pantalla 2026-04-18 202558" src="https://github.com/user-attachments/assets/92fbf843-05e8-43cb-82ae-13edfaf8a0b4" />

<img width="841" height="352" alt="Captura de pantalla 2026-04-18 202620" src="https://github.com/user-attachments/assets/2d68bc71-80e2-4ae4-bdc4-ddd428089e90" />


 Tecnologias usadas

- Lenguaje: C#
- Paradigma: Programación Orientada a Objetos (POO)
- Estructuras usadas: enum, class, List, if, switch, for
