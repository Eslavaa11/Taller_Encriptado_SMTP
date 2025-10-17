==========================================================
CIFRADO Y ENVÍO DE MENSAJES (ENCRIPTADO Y SMTP)
Autor: Andres Eslava
==========================================================

Proyecto hecho en Unity para el taller de Encriptación.
El objetivo fue crear una pequeña aplicación que permita
escribir un mensaje, cifrarlo con tres filtros, y enviarlo
por correo usando el protocolo SMTP.

----------------------------------------------------------
1. FUNCIONAMIENTO GENERAL
----------------------------------------------------------
El usuario escribe un mensaje y un correo destino.
Al presionar "Enviar", el texto pasa por tres filtros
de encriptación creados a mano (sin librerías externas).
El resultado es un mensaje cifrado que se envía por correo.

En la parte inferior se puede pegar ese texto cifrado y,
al dar clic en "Descifrar", la app aplica los filtros
inversos para recuperar el texto original.

----------------------------------------------------------
2. FILTROS DE CIFRADO
----------------------------------------------------------
Los filtros funcionan uno detrás del otro:

(1) Filtro Murciélago:
    Reemplaza las letras de la palabra "murciélago" por
    los números del 0 al 9. Es un método clásico y simple.

(2) Filtro Morse:
    Convierte las letras y números a puntos y rayas,
    tal como en el código Morse usado por los scouts
    o telegrafía.

(3) Filtro Numérico:
    Cambia los símbolos del Morse por números:
    '.' = 1, '-' = 2 y ' ' (espacio) → 0.
    Así el mensaje final queda completamente numérico.

Para desencriptar, el proceso se hace al revés:
Numérico - Morse - Murciélago.

----------------------------------------------------------
3. SMTP
----------------------------------------------------------
Se configuró el envío por correo usando Gmail con un
usuario propio y una "clave de aplicación" para permitir
el acceso seguro.  
El mensaje cifrado se envía correctamente al correo
especificado.

----------------------------------------------------------
4. INTERFAZ
----------------------------------------------------------
La interfaz fue creada con Unity Canvas y campos TMP.
Tiene botones simples de Enviar y Descifrar,
y un texto de estado que indica si la acción fue exitosa.

----------------------------------------------------------
5. CONCLUSIÓN
----------------------------------------------------------
El proyecto cumple con los tres filtros de cifrado,
la comunicación SMTP y la interfaz funcional.
Todo fue programado desde cero de forma sencilla
y entendible, aplicando la lógica paso a paso.