# Unity 3D Escape Room

Egyszerű, belső nézetes 3D szabadulószoba prototípus Unity környezetben, amely három egymásra épülő logikai és ügyességi feladványt tartalmaz. A pálya beépített Unity primitívekből (`Cube`, `Sphere`, `Cylinder`) és ingyenes textúracsomagokból épül fel, moduláris C# Raycast interakciós rendszerrel.

## Játékmenet és kihívások

1. **A rejtett kapcsoló:** Az asztalon található doboz eltüntetése után elérhetővé válik egy piros gomb, amely felkapcsolja a falon lévő színkódot megvilágító fényt.
2. **A színkód terminál:** A falon megjelent színsorrendet a terminál gombjain beütve eltűnik a szoba közepén lévő zárt láda, felfedve a kulcsgömböt.
3. **A végső kulcs:** A világító gömb felvétele és a kijárat melletti talapzatra helyezése kinyitja a kijárati ajtót.

## Irányítás

* **Mozgás:** `W`, `A`, `S`, `D`
* **Körbenézés:** Egér
* **Interakció:** Bal egérgomb (a képernyő közepén található célkereszttel)

## Technikai felépítés

* **Motor:** Unity 6 (Universal Render Pipeline)
* **Kódstruktúra:** Interfész-alapú Raycast interakció (`IInteractable`, `PlayerInteractor`), belső nézetes karakterirányítás (`FirstPersonController`) és központi állapotkezelő (`EscapeRoomManager`).
