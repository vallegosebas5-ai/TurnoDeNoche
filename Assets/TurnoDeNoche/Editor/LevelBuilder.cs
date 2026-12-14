#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Menú "Turno de Noche": arma las escenas de los niveles automáticamente.
// Funciona con el pipeline Built-in (Standard) y con URP.
public static class LevelBuilder
{
    const string Root = "Assets/TurnoDeNoche";
    const string Gen = Root + "/Generado";
    const string Scene1 = Root + "/Nivel1_ElContador.unity";
    const string Scene2 = Root + "/Nivel2_LaGaviota.unity";
    const string Scene3 = Root + "/Nivel3_LaCasaDelLago.unity";
    const string SceneMenu = Root + "/MenuPrincipal.unity";
    const float WallH = 2.7f, WallT = 0.08f;

    static Transform level;
    static Material mWall, mCeiling, mWood, mDarkWood, mCounter, mWhite, mMetal, mDoor, mGreen, mStain, mStainUV;

    // ---------- Menú ----------

    [MenuItem("Turno de Noche/Construir menú principal", false, 0)]
    public static void MenuMain()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ResetModelCount();
        BuildMenu();
        Done("Menú principal construido.");
    }

    [MenuItem("Turno de Noche/Construir nivel 1", false, 1)]
    public static void MenuLevel1()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ResetModelCount();
        BuildLevel1();
        Done("Nivel 1 «El contador» construido.");
    }

    [MenuItem("Turno de Noche/Construir nivel 2", false, 2)]
    public static void MenuLevel2()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ResetModelCount();
        BuildLevel2();
        Done("Nivel 2 «La Gaviota» construido.");
    }

    [MenuItem("Turno de Noche/Construir nivel 3", false, 3)]
    public static void MenuLevel3()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ResetModelCount();
        BuildLevel3();
        Done("Nivel 3 «La casa del lago» construido.");
    }

    [MenuItem("Turno de Noche/Construir todos los niveles", false, 20)]
    public static void MenuAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ResetModelCount();
        BuildLevel1();
        BuildLevel2();
        BuildLevel3();
        BuildMenu();
        Done("Menú principal y niveles 1, 2 y 3 construidos. Está abierto el menú principal.");
    }

    [MenuItem("Turno de Noche/Borrar partida guardada", false, 40)]
    public static void MenuResetSave()
    {
        SaveData.Reset();
        EditorUtility.DisplayDialog("Turno de Noche", "Partida borrada: dinero, mejoras y niveles desbloqueados vuelven a cero.", "Listo");
    }

    static void Done(string msg)
    {
        EditorUtility.DisplayDialog("Turno de Noche", msg + "\n\nPulsa Play para jugar." + ModelReport(), "Listo");
        ResetModelCount();
    }

    // ---------- Nivel 1: El contador (departamento 3B, 20 x 14 m) ----------
    // Sala (0-9, 0-8) · Cocina (9-15, 0-7) · Baño (15-20, 0-7) · Pasillo (9-20, 7-9)
    // Dormitorio (0-9, 8-14) · Estudio del contador (9-20, 9-14). Puerta de salida al este (x = 20).
    // Coordenadas: x = este, z = norte. Los modelos miran hacia "yaw": 0 = norte, 90 = este, 180 = sur, -90 = oeste.

    static void BuildLevel1()
    {
        var scene = Begin("Departamento 3B");

        Material floorSala = TexMat("PisoSala", Planks("MaderaSala", new Color(0.50f, 0.35f, 0.23f), 1), 0.25f);
        Material floorKitchen = TexMat("PisoCocina", Checker("Damero", new Color(0.85f, 0.85f, 0.82f), new Color(0.22f, 0.24f, 0.27f), 4), 0.3f);
        Material floorBed = TexMat("PisoDormitorio", Planks("MaderaDormitorio", new Color(0.42f, 0.29f, 0.20f), 2), 0.2f);
        Material floorHall = TexMat("PisoPasillo", Planks("MaderaPasillo", new Color(0.55f, 0.42f, 0.30f), 3), 0.25f);
        Material floorBath = TexMat("PisoBano", Tiles("AzulejoPiso", new Color(0.74f, 0.82f, 0.87f), new Color(0.52f, 0.56f, 0.58f), 5, 11), 0.35f);
        Material floorStudy = TexMat("PisoEstudio", Planks("MaderaEstudio", new Color(0.33f, 0.23f, 0.17f), 4), 0.25f);
        Material wallTiles = TexMat("AzulejoPared", Tiles("AzulejoBlanco", new Color(0.93f, 0.94f, 0.95f), new Color(0.68f, 0.70f, 0.72f), 6, 12), 0.45f);
        Material landing = TexMat("Rellano", Concrete("CementoRellano", new Color(0.45f, 0.45f, 0.44f), 41, 0.12f), 0.05f);
        Material sofa = Mat("Sofa", new Color(0.24f, 0.31f, 0.41f));
        Material fabric = Mat("Tela", new Color(0.48f, 0.42f, 0.54f));
        Material rug = Mat("Alfombra", new Color(0.48f, 0.23f, 0.20f));
        Material ceramic = Mat("Ceramica", new Color(0.90f, 0.92f, 0.93f));
        Material mirror = Mat("Espejo", new Color(0.62f, 0.72f, 0.80f));

        // Pisos y techo
        Box("Piso sala", 0, 0, 9, 9, -0.1f, 0.1f, floorSala);
        Box("Piso cocina", 9, 0, 15, 7, -0.1f, 0.1f, floorKitchen);
        Box("Piso baño", 15, 0, 20, 7, -0.1f, 0.1f, floorBath);
        Box("Piso pasillo", 9, 7, 20, 9, -0.1f, 0.1f, floorHall);
        Box("Piso dormitorio", 0, 9, 9, 14, -0.1f, 0.1f, floorBed);
        Box("Piso estudio", 9, 9, 20, 14, -0.1f, 0.1f, floorStudy);
        Box("Rellano", 20, 6.5f, 22, 9.5f, -0.1f, 0.1f, landing);
        Box("Techo", 0, 0, 20, 14, WallH, 0.1f, mCeiling);

        // Paredes (con huecos para las puertas)
        Wall(0, 0, 20, 0); Wall(0, 14, 20, 14); Wall(0, 0, 0, 14);
        Wall(20, 0, 20, 7.4f); Wall(20, 8.6f, 20, 14);
        Wall(9, 0, 9, 2.4f); Wall(9, 3.6f, 9, 7.4f); Wall(9, 8.6f, 9, 14); // sala | cocina; sala | pasillo; dormitorio | estudio
        Wall(0, 9, 6.0f, 9); Wall(7.2f, 9, 9, 9);                       // sala | dormitorio
        Wall(9, 7, 10, 7); Wall(11.2f, 7, 16, 7); Wall(17, 7, 20, 7);   // cocina y baño | pasillo
        Wall(15, 0, 15, 7);                                             // cocina | baño
        Wall(9, 9, 12, 9); Wall(13.2f, 9, 20, 9);                       // pasillo | estudio
        ExitDoorAt(20f, 7.4f, 8.6f);
        DoorAt(true, 9f, 2.4f, 3.6f);       // sala | cocina
        DoorAt(true, 9f, 7.4f, 8.6f, true); // sala | pasillo (bisagra al norte)
        DoorAt(false, 9f, 6.0f, 7.2f);      // sala | dormitorio
        DoorAt(false, 7f, 10.0f, 11.2f, true); // cocina | pasillo (bisagra al este)
        DoorAt(false, 7f, 16.0f, 17.0f);    // baño | pasillo
        DoorAt(false, 9f, 12.0f, 13.2f);    // pasillo | estudio

        Transform fu = Group("Muebles");
        // Sala
        Model("Sofa", new Vector3(0.55f, 0f, 5.0f), 90f, sofa, fu);
        Model("Alfombra", new Vector3(2.2f, 0.006f, 5.0f), 0f, rug, fu);   // un poco más alta que el piso (evita parpadeo)
        Model("MesaDeCentro", new Vector3(2.3f, 0f, 5.0f), 0f, mWood, fu);
        Model("MuebleTV", new Vector3(8.55f, 0f, 5.2f), -90f, mDarkWood, fu);
        Model("Biblioteca", new Vector3(4.5f, 0f, 0.25f), 0f, mWood, fu);
        // Cocina en L contra las paredes sur y este
        Model("CocinaCompleta", new Vector3(12.175f, 0f, 2.405f), -90f, mCounter, fu, true);
        OpenableModel("HeladeraAbrible", "Heladera", new Vector3(9.46f, 0f, 6.5f), 90f, mWhite, fu);
        OpenableModel("CocinaHorno", "Horno", new Vector3(10.93f, 0f, 0.40f), 0f, mWhite, fu);   // en el hueco bajo la campana
        // el hueco del modelo mide 1,24 m y la cocina 0,76: muebles angostos a los costados (si no, queda un vacío)
        RellenoMesada(10.31f, 10.55f);
        RellenoMesada(11.31f, 11.55f);
        Box("Lavavajillas", 14.1f, 2.65f, 14.92f, 3.43f, 0f, 0.9f, mMetal);
        Model("MesaRestaurante", new Vector3(12.3f, 0f, 4.9f), 0f, mWood, fu);
        Model("Silla3", new Vector3(12.3f, 0f, 5.7f), 180f, mWood, fu);
        // Baño: inodoro, bañera, lavabo colgado (sirve para enjuagar) y espejo
        Model("Inodoro", new Vector3(19.6f, 0f, 1.0f), -90f, ceramic, fu);
        Model("Banera", new Vector3(17.95f, 0f, 6.535f), 180f, ceramic, fu);
        GameObject lavabo = Model("Lavabo", new Vector3(16.0f, 0.4f, 0.43f), 0f, ceramic, fu);
        Water lavaboWater = lavabo.AddComponent<Water>();
        lavaboWater.infinite = true;
        lavaboWater.displayLabel = "lavabo";
        Model("Espejo", new Vector3(16.0f, 1.25f, 0.12f), 0f, mirror, fu);
        // Más cosas en el baño (pared este: lavarropas, estante con toallas y cesto; pared sur: mueble bajo)
        Model("Lavarropas", new Vector3(19.58f, 0f, 3.6f), -90f, mWhite, fu);
        Model("EstanteBano", new Vector3(19.73f, 0f, 4.75f), -90f, mWhite, fu);
        Model("CestoRopa", new Vector3(19.6f, 0f, 5.6f), -90f, mWood, fu);
        Model("MuebleBano", new Vector3(15.33f, 0f, 2.2f), 90f, mWhite, fu);     // pared oeste, debajo del toallero
        Model("Balanza", new Vector3(18.5f, 0f, 0.5f), 10f, mWhite, fu);
        Model("PapeleraBano", new Vector3(19.65f, 0f, 1.75f), -90f, mWhite, fu);
        Model("EscobillaBano", new Vector3(19.72f, 0f, 0.42f), 0f, mWhite, fu);
        NoCollider(Model("PortaRollo", new Vector3(19.9f, 0.7f, 1.55f), -90f, mMetal, fu));
        NoCollider(Model("AlfombraBano", new Vector3(17.95f, 0f, 5.7f), 0f, mWhite, fu));
        GameObject alfLav = Model("AlfombraBano", new Vector3(16.0f, 0f, 1.0f), 0f, mWhite, fu);
        NoCollider(alfLav);
        alfLav.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
        NoCollider(Model("CortinaDucha", new Vector3(17.95f, 0f, 6.17f), 0f, mWhite, fu));
        // Azulejos en las paredes del baño (hasta 1,4 m) y salpicadero de la cocina
        NoCollider(Box("Azulejos", 15.08f, 0.08f, 19.92f, 0.095f, 0, 1.4f, wallTiles));
        NoCollider(Box("Azulejos", 19.905f, 0.08f, 19.92f, 6.92f, 0, 1.4f, wallTiles));
        NoCollider(Box("Azulejos", 15.08f, 0.08f, 15.095f, 6.92f, 0, 1.4f, wallTiles));
        NoCollider(Box("Azulejos", 15.08f, 6.905f, 16.0f, 6.92f, 0, 1.4f, wallTiles));
        NoCollider(Box("Azulejos", 17.0f, 6.905f, 19.92f, 6.92f, 0, 1.4f, wallTiles));
        NoCollider(Box("Salpicadero", 9.43f, 0.08f, 14.92f, 0.095f, 0.92f, 0.63f, wallTiles));
        NoCollider(Box("Salpicadero", 14.905f, 0.08f, 14.92f, 4.73f, 0.92f, 0.63f, wallTiles));
        // Dormitorio
        Model("Cama", new Vector3(3.0f, 0f, 12.87f), 180f, fabric, fu);
        OpenableModel("MesitaAbrible", "MesaDeLuz", new Vector3(4.3f, 0f, 13.69f), 180f, mWood, fu);
        OpenableModel("RoperoAbrible", "Ropero", new Vector3(0.38f, 0f, 10.0f), 90f, mDarkWood, fu);
        // Estudio del contador
        Model("MesaComedor", new Vector3(15.0f, 0f, 12.5f), 180f, mWood, fu);   // escritorio
        Model("SillaComedor", new Vector3(15.0f, 0f, 11.72f), 0f, mWood, fu);   // su silla (ahí está el contador)
        Model("Biblioteca", new Vector3(11.0f, 0f, 13.75f), 180f, mWood, fu);
        Model("Cajon", new Vector3(18.9f, 0f, 13.55f), 0f, mWood, fu);
        Model("Cajon2", new Vector3(18.0f, 0f, 13.55f), 0f, mWood, fu);
        Model("Cajon", new Vector3(18.9f, 0.52f, 13.55f), 15f, mWood, fu);

        // Decoración de paredes
        Transform dc = Group("Decoración");
        Material frameGold = Mat("MarcoDorado", new Color(0.72f, 0.56f, 0.26f));
        Material frameBlack = Mat("MarcoNegro", new Color(0.08f, 0.08f, 0.08f));
        Material curtainSala = Mat("CortinaSala", new Color(0.55f, 0.42f, 0.30f));
        Material curtainBed = Mat("CortinaDormitorio", new Color(0.36f, 0.30f, 0.45f));
        Material curtainStudy = Mat("CortinaEstudio", new Color(0.30f, 0.36f, 0.30f));
        //   sala
        Cuadro(dc, "cuadro_paisaje", 0f, 1.75f, 5.0f, 'E', 1.2f, 0.8f, frameGold);          // sobre el sofá
        Ventana(dc, 2.0f, 1.5f, 0f, 'N', 1.1f, 1.2f, curtainSala);
        Cuadro(dc, "cuadro_flores", 6.0f, 1.6f, 0f, 'N', 0.44f, 0.55f, frameBlack);
        Cuadro(dc, "cuadro_abstracto", 9f, 1.9f, 5.2f, 'W', 0.44f, 0.55f, frameBlack);     // sobre la tele
        Cuadro(dc, "cuadro_retrato", 1.7f, 1.6f, 9f, 'S', 0.44f, 0.55f, frameGold);
        Reloj(dc, 3.4f, 2.0f, 9f, 'S');
        Interruptor(dc, 9f, 1.2f, 2.2f, 'W');
        Interruptor(dc, 9f, 1.2f, 7.22f, 'W');
        //   cocina
        Reloj(dc, 9f, 2.0f, 5.3f, 'E', 0.32f);
        Repisa(dc, 12.4f, 1.7f, 7f, 'S', 0.8f, 1);
        Cartel(dc, "calendario", 13.6f, 1.45f, 7f, 'S', 0.3f, 0.45f);
        Extintor(dc, 15f, 6.2f, 'W');
        //   baño
        Ventana(dc, 20f, 1.75f, 2.6f, 'W', 0.6f, 0.6f, null);
        Toallero(dc, 15f, 1.25f, 3.5f, 'E', 0.015f, new Color(0.35f, 0.55f, 0.6f));
        //   pasillo
        Cuadro(dc, "cuadro_mar", 10.9f, 1.6f, 9f, 'S', 0.9f, 0.6f, frameGold);
        Cuadro(dc, "poster_cine", 13.6f, 1.5f, 7f, 'N', 0.5f, 0.75f, frameBlack, 0.03f);
        Cuadro(dc, "cuadro_ciudad", 17.5f, 1.6f, 9f, 'S', 0.9f, 0.6f, frameBlack);
        //   dormitorio
        Cuadro(dc, "cuadro_barco", 3.0f, 1.7f, 14f, 'S', 0.56f, 0.7f, frameGold);         // sobre la cama
        Ventana(dc, 0f, 1.5f, 12.4f, 'E', 1.0f, 1.2f, curtainBed);
        Cuadro(dc, "cuadro_abstracto", 9f, 1.6f, 11.5f, 'W', 0.44f, 0.55f, frameBlack);
        //   estudio
        Cuadro(dc, "diploma", 14.55f, 1.65f, 14f, 'S', 0.44f, 0.33f, frameBlack, 0.03f);
        Cuadro(dc, "diploma", 15.45f, 1.65f, 14f, 'S', 0.44f, 0.33f, frameBlack, 0.03f);
        Cuadro(dc, "corcho", 9f, 1.5f, 11.5f, 'E', 1.2f, 0.8f, mWood, 0.04f);
        Ventana(dc, 20f, 1.5f, 11.6f, 'W', 1.0f, 1.2f, curtainStudy);
        Reloj(dc, 17.5f, 2.0f, 9f, 'N');
        Repisa(dc, 15.5f, 1.6f, 9f, 'N', 1.0f, 2);

        // Luces
        PointLight("Lámpara sala", new Vector3(4.5f, 2.4f, 4.0f), new Color(1f, 0.71f, 0.47f), 1.6f, 10f);
        PointLight("Luz cocina", new Vector3(12.0f, 2.5f, 3.0f), new Color(0.79f, 0.86f, 1f), 1.5f, 9f);
        PointLight("Luz baño", new Vector3(17.5f, 2.4f, 3.5f), new Color(0.85f, 0.92f, 1f), 1.3f, 8f);
        PointLight("Luz dormitorio", new Vector3(4.0f, 2.4f, 11.0f), new Color(1f, 0.70f, 0.45f), 0.9f, 9f);
        PointLight("Velador", new Vector3(4.3f, 1.1f, 13.4f), new Color(1f, 0.63f, 0.38f), 1.2f, 6f);
        PointLight("Lámpara del estudio", new Vector3(14.5f, 2.4f, 11.5f), new Color(1f, 0.75f, 0.5f), 1.4f, 10f);
        Light flicker = PointLight("Luz pasillo (parpadea)", new Vector3(15f, 2.5f, 8f), new Color(0.91f, 0.93f, 1f), 1.2f, 8f);
        Light siren = PointLight("Luz de sirena", new Vector3(21.5f, 1.6f, 8f), Color.red, 0f, 9f);

        // Manchas del piso (28)
        Transform st = Group("Manchas");
        Vector2[] floorStains = {
            // sala
            new Vector2(4.0f, 2.0f), new Vector2(5.5f, 3.4f), new Vector2(6.6f, 1.6f), new Vector2(4.8f, 6.4f),
            new Vector2(7.2f, 6.8f), new Vector2(6.2f, 4.0f), new Vector2(1.8f, 1.8f), new Vector2(3.2f, 7.3f),
            // cocina
            new Vector2(10.2f, 2.0f), new Vector2(12.0f, 3.0f), new Vector2(13.2f, 2.2f), new Vector2(10.6f, 4.6f), new Vector2(12.8f, 6.2f),
            // pasillo
            new Vector2(11.0f, 8.0f), new Vector2(14.0f, 8.2f), new Vector2(17.0f, 7.8f), new Vector2(18.6f, 8.4f),
            // baño
            new Vector2(16.5f, 2.5f), new Vector2(18.4f, 3.5f), new Vector2(17.4f, 4.9f),
            // dormitorio
            new Vector2(5.8f, 11.0f), new Vector2(2.6f, 10.4f), new Vector2(6.8f, 13.0f), new Vector2(1.4f, 12.4f),
            // estudio
            new Vector2(12.5f, 11.0f), new Vector2(16.8f, 12.0f), new Vector2(18.5f, 10.6f), new Vector2(10.5f, 10.4f)
        };
        for (int i = 0; i < floorStains.Length; i++) FloorStain(st, floorStains[i], i, false);

        // Manchas de esponja (paredes y muebles)
        MakeStain(st, new Vector3(7.0f, 1.2f, 0.09f), Quaternion.Euler(0f, 180f, 0f), 0.6f, false, true);    // pared sur de la sala
        MakeStain(st, new Vector3(0.09f, 1.1f, 1.8f), Quaternion.Euler(0f, -90f, 0f), 0.55f, false, true);   // pared oeste de la sala
        MakeStain(st, new Vector3(2.2f, 0.455f, 4.8f), Quaternion.Euler(90f, 20f, 0f), 0.35f, false, true);  // mesa de centro
        MakeStain(st, new Vector3(12.3f, 0.955f, 0.45f), Quaternion.Euler(90f, 30f, 0f), 0.4f, false, true);  // mesada de la cocina (sobre la mesada, no en el hueco)
        MakeStain(st, new Vector3(15.0f, 1.2f, 8.91f), Quaternion.Euler(0f, 0f, 0f), 0.6f, false, true);     // pared del pasillo
        MakeStain(st, new Vector3(15.2f, 0.765f, 12.4f), Quaternion.Euler(90f, 40f, 0f), 0.35f, false, true); // escritorio
        MakeStain(st, new Vector3(19.895f, 1.2f, 4.0f), Quaternion.Euler(0f, 90f, 0f), 0.55f, false, true);   // pared del baño

        // Objetos fuera de lugar (7)
        Transform ms = Group("Desorden");
        Material lampMat = Mat("Lampara", new Color(0.86f, 0.80f, 0.66f));
        Material bookRed = Mat("LibroRojo", new Color(0.55f, 0.15f, 0.12f));
        Material bookBlue = Mat("LibroAzul", new Color(0.15f, 0.25f, 0.5f));
        Material frame = Mat("Cuadro", new Color(0.35f, 0.42f, 0.30f));
        Material pillow = Mat("Almohada", new Color(0.9f, 0.9f, 0.86f));
        MakeMessyModel(ms, "La silla", "Silla", mWood, new Vector3(10.5f, 0.23f, 3.4f), new Vector3(-90f, 30f, 0f), new Vector3(12.3f, 0f, 4.1f), 0f);
        MakeMessyModel(ms, "La lámpara de pie", "LamparaDePie", lampMat, new Vector3(2.0f, 0.23f, 7.0f), new Vector3(0f, 0f, 90f), new Vector3(0.5f, 0f, 7.45f), 0f);
        MakeMessyModel(ms, "El libro", "Libro", bookRed, new Vector3(3.6f, 0f, 6.6f), new Vector3(0f, 40f, 0f), new Vector3(2.15f, 0.45f, 5.0f), 20f);
        MakeMessyModel(ms, "El libro", "Libro2", bookBlue, new Vector3(4.2f, 0f, 2.4f), new Vector3(0f, -20f, 0f), new Vector3(2.15f, 0.486f, 5.0f), 5f);
        MakeMessyModel(ms, "El cuadro", "Cuadro", frame, new Vector3(5.5f, 0.13f, 12.5f), new Vector3(90f, 0f, 0f), new Vector3(4.3f, 0.6f, 13.6f), 180f);
        // La cama ya trae sus almohadas: este almohadón va acostado en el extremo del sofá
        MakeMessyModel(ms, "El almohadón", "Almohada", pillow, new Vector3(5.6f, 0f, 7.6f), new Vector3(0f, 40f, 0f), new Vector3(0.62f, 0.525f, 5.82f), 90f);
        MakeMessyModel(ms, "La silla", "Silla2", mWood, new Vector3(16.6f, 0.26f, 10.6f), new Vector3(-90f, 60f, 0f), new Vector3(15.0f, 0f, 13.35f), 180f);   // silla de visitas, del otro lado del escritorio

        // Agua: 3 baldes y el fregadero de la cocina (el lavabo del baño está con los muebles)
        MakeBucket(new Vector3(7.8f, 0f, 0.5f));
        MakeBucket(new Vector3(14.4f, 0f, 7.45f));
        MakeBucket(new Vector3(19.4f, 0f, 10.0f));
        MakeSink(new Vector3(13.0f, 0.918f, 0.4f));

        // Pruebas (8)
        Transform ev = Group("Pruebas");
        Color brass = new Color(0.79f, 0.63f, 0.24f);
        MakeEvidence(ev, "Casquillo", new Vector3(6.0f, 0.03f, 2.6f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, 0, 90), brass);
        MakeEvidence(ev, "Vaso con huellas", new Vector3(2.3f, 0.51f, 4.7f), PrimitiveType.Cylinder, new Vector3(0.09f, 0.06f, 0.09f), Quaternion.identity, new Color(0.75f, 0.84f, 0.88f));
        MakeEvidence(ev, "Teléfono roto", new Vector3(12.6f, 0.015f, 1.6f), PrimitiveType.Cube, new Vector3(0.16f, 0.02f, 0.3f), Quaternion.Euler(0, 35, 0), new Color(0.11f, 0.12f, 0.14f));
        MakeEvidence(ev, "Billetera del contador", new Vector3(7.9f, 0.015f, 10.3f), PrimitiveType.Cube, new Vector3(0.2f, 0.03f, 0.12f), Quaternion.identity, new Color(0.36f, 0.23f, 0.13f));
        MakeEvidence(ev, "Guante de cuero", new Vector3(17.8f, 0.02f, 8.3f), PrimitiveType.Cube, new Vector3(0.22f, 0.04f, 0.12f), Quaternion.Euler(0, -25, 0), new Color(0.16f, 0.11f, 0.08f));
        MakeEvidence(ev, "Llaves del auto", new Vector3(17.0f, 0.015f, 1.4f), PrimitiveType.Cube, new Vector3(0.1f, 0.012f, 0.04f), Quaternion.Euler(0, 20, 0), new Color(0.72f, 0.74f, 0.76f));
        MakeEvidence(ev, "Agenda del contador", new Vector3(15.3f, 0.78f, 12.6f), PrimitiveType.Cube, new Vector3(0.15f, 0.03f, 0.21f), Quaternion.Euler(0, 10, 0), new Color(0.45f, 0.1f, 0.1f));
        MakeEvidence(ev, "Casquillo", new Vector3(13.6f, 0.03f, 10.8f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, 60, 90), brass);

        // Cuerpo (1): el contador, en su estudio
        Transform bd = Group("Cuerpos");
        MakeBodyPosed(bd, "El contador", new Vector3(15.0f, 0f, 11.69f), 0f, "escritorio", 0.05f);   // desplomado sobre su escritorio

        // Documento secreto (usa los textos por defecto): sobre la mesa de la cocina
        MakeDoc("Documento: libro de cuentas", new Vector3(12.4f, 0.771f, 5.05f), Quaternion.Euler(90f, 17f, 0f),
            new Vector3(0.24f, 0.32f, 1f), PrimitiveType.Quad, new Color(0.91f, 0.886f, 0.816f), null, null, null, "HojaDeCuentas");

        // Jugador y reglas
        MakePlayer(new Vector3(19.2f, 0.05f, 8f), -90f);
        GameManager gm = MakeGameManager(siren, flicker);
        gm.requiredClean = 0.9f;   // con menos, la policía te captura
        Transform rooms = Group("Cuartos");
        MakeRoom(rooms, "Sala", "la", 0f, 0f, 9f, 9f);
        MakeRoom(rooms, "Cocina", "la", 9f, 0f, 15f, 7f);
        MakeRoom(rooms, "Baño", "el", 15f, 0f, 20f, 7f);
        MakeRoom(rooms, "Pasillo", "el", 9f, 7f, 20f, 9f);
        MakeRoom(rooms, "Dormitorio", "el", 0f, 9f, 9f, 14f);
        MakeRoom(rooms, "Estudio", "el", 9f, 9f, 20f, 14f);
        gm.totalTime = 600f;   // 10 minutos
        gm.nextScene = "Nivel2_LaGaviota";

        Save(scene, Scene1);
    }

    // ---------- Nivel 2: La Gaviota (restaurante en el muelle 4, 22 x 16 m) ----------
    // Salón (0-14, 0-16) con la barra en L en la esquina sureste · Cocina (14-22, 0-8) · Depósito (14-22, 8-16).
    // Puerta trasera (salida) al este del depósito.

    static void BuildLevel2()
    {
        var scene = Begin("Restaurante La Gaviota");
        mWall = TexMat("ParedRestaurante", Wallpaper("PapelRestaurante", new Color(0.46f, 0.17f, 0.15f), new Color(0.40f, 0.14f, 0.13f)), 0.05f);
        mZocalo = Mat("ZocaloRestaurante", new Color(0.22f, 0.14f, 0.10f));
        mMoldura = Mat("MolduraRestaurante", new Color(0.80f, 0.70f, 0.50f));

        Material floorSalon = TexMat("PisoSalon", Planks("MaderaSalon", new Color(0.36f, 0.22f, 0.15f), 5), 0.3f);
        Material floorKitchen = TexMat("PisoCocinaRestaurante", Tiles("AzulejoCocina", new Color(0.86f, 0.86f, 0.84f), new Color(0.45f, 0.45f, 0.45f), 4, 13), 0.35f);
        Material floorStore = TexMat("PisoDeposito", Concrete("CementoDeposito", new Color(0.46f, 0.47f, 0.48f), 42, 0.15f), 0.05f);
        Material alley = TexMat("Callejon", Concrete("Asfalto", new Color(0.20f, 0.21f, 0.23f), 43, 0.2f), 0.1f);
        Material wallTiles = TexMat("AzulejoPared", Tiles("AzulejoBlanco", new Color(0.93f, 0.94f, 0.95f), new Color(0.68f, 0.70f, 0.72f), 6, 12), 0.45f);
        Material tableMat = Mat("MesaRestaurante", new Color(0.50f, 0.33f, 0.21f));
        Material neon = Mat("NeonRosa", new Color(1f, 0.35f, 0.65f));
        if (neon.HasProperty("_EmissionColor")) { neon.EnableKeyword("_EMISSION"); neon.SetColor("_EmissionColor", new Color(1f, 0.3f, 0.6f) * 2f); }
        Material bottleGreen = Mat("BotellaVerde", new Color(0.18f, 0.42f, 0.26f));
        Material bottleAmber = Mat("BotellaAmbar", new Color(0.62f, 0.38f, 0.14f));

        // Pisos y techo
        Box("Piso salón", 0, 0, 14, 16, -0.1f, 0.1f, floorSalon);
        Box("Piso cocina", 14, 0, 22, 8, -0.1f, 0.1f, floorKitchen);
        Box("Piso depósito", 14, 8, 22, 16, -0.1f, 0.1f, floorStore);
        Box("Callejón", 22, 10.5f, 24, 13.5f, -0.1f, 0.1f, alley);
        Box("Techo", 0, 0, 22, 16, WallH, 0.1f, mCeiling);

        // Paredes
        Wall(0, 0, 22, 0); Wall(0, 16, 22, 16); Wall(0, 0, 0, 16);
        Wall(22, 0, 22, 11.4f); Wall(22, 12.6f, 22, 16);
        Wall(14, 0, 14, 5.6f); Wall(14, 6.8f, 14, 10.0f); Wall(14, 11.2f, 14, 16);   // salón | cocina y depósito
        Wall(14, 8, 16, 8); Wall(17.2f, 8, 22, 8);                                    // cocina | depósito
        ExitDoorAt(22f, 11.4f, 12.6f);                                                // puerta trasera
        DoorAt(true, 14f, 5.6f, 6.8f);      // salón | cocina (lejos de la barra)
        DoorAt(true, 14f, 10.0f, 11.2f);    // salón | depósito
        DoorAt(false, 8f, 16.0f, 17.2f);    // cocina | depósito

        Transform fu = Group("Muebles");
        // Barra en L: la zona del barman queda contra las paredes y da a la puerta de la cocina
        Model("Barra", new Vector3(11.31f, 0f, 2.74f), 0f, mDarkWood, fu, true);   // corrida 45 cm al oeste: deja 1 m de paso junto a la pared
        Model("EstanteDePared", new Vector3(12.0f, 1.3f, 0.13f), 0f, mWood, fu);
        NoCollider(Box("Cartel de neón LA GAVIOTA (caja)", 10.75f, 0.08f, 13.25f, 0.11f, 2.03f, 0.53f, Mat("NeonCaja", new Color(0.05f, 0.05f, 0.07f))));
        Transform neonSign = Anchor(level, "Cartel de neón LA GAVIOTA", 12.0f, 2.295f, 0f, 'N', 0.031f);
        Lamina(neonSign, 2.4f, 0.5f, 0f, DecoMat("neon_gaviota", new Color(1f, 0.35f, 0.65f), 1.8f));
        // Botellas en el estante de la barra (dos estantes)
        {
            Color[] liquor = { new Color(0.55f, 0.32f, 0.1f), new Color(0.15f, 0.35f, 0.2f), new Color(0.75f, 0.75f, 0.7f), new Color(0.4f, 0.12f, 0.1f), new Color(0.85f, 0.6f, 0.2f), new Color(0.2f, 0.25f, 0.45f) };
            Material cap = Mat("TapaBotella", new Color(0.7f, 0.6f, 0.3f));
            var rb = new System.Random(12);
            foreach (float sy in new[] { 1.085f, 1.315f })
                for (int i = 0; i < 11; i++)
                {
                    float bx = 11.12f + i * 0.17f + (float)rb.NextDouble() * 0.03f;
                    float bh = 0.13f + (float)rb.NextDouble() * 0.05f;
                    Material bm = Mat("Licor" + (i % liquor.Length), liquor[(i + (sy > 1.2f ? 2 : 0)) % liquor.Length]);
                    Part(level, PrimitiveType.Cylinder, new Vector3(bx, sy + bh / 2f, 0.13f), new Vector3(0.06f, bh / 2f, 0.06f), bm, "Botella de licor");
                    Part(level, PrimitiveType.Cylinder, new Vector3(bx, sy + bh + 0.025f, 0.13f), new Vector3(0.022f, 0.025f, 0.022f), bm, "Cuello");
                    Part(level, PrimitiveType.Cylinder, new Vector3(bx, sy + bh + 0.055f, 0.13f), new Vector3(0.024f, 0.006f, 0.024f), cap, "Tapa");
                }
        }
        Model("Taburete2", new Vector3(10.35f, 0f, 5.25f), 0f, mMetal, fu);
        Model("Taburete2", new Vector3(11.15f, 0f, 5.25f), 0f, mMetal, fu);
        Model("Taburete2", new Vector3(11.95f, 0f, 5.25f), 0f, mMetal, fu);

        // Mesas del salón (la mesa 5 está volcada: ver Desorden)
        Vector2[] tables = {
            new Vector2(2.0f, 2.0f), new Vector2(5.0f, 2.0f), new Vector2(8.0f, 2.0f),
            new Vector2(2.0f, 6.5f), new Vector2(8.0f, 6.5f),
            new Vector2(2.0f, 11.0f), new Vector2(5.0f, 11.0f), new Vector2(8.0f, 11.0f), new Vector2(11.5f, 9.5f),
            new Vector2(2.0f, 14.6f), new Vector2(5.0f, 14.6f)
        };
        for (int i = 0; i < tables.Length; i++)
        {
            Vector2 t = tables[i];
            Model("MesaRestaurante", new Vector3(t.x, 0f, t.y), 0f, tableMat, fu);
            Model(i % 2 == 0 ? "Silla3" : "Silla2", new Vector3(t.x, 0f, t.y - 0.75f), 0f, mWood, fu);
            Model(i % 2 == 0 ? "Silla2" : "Silla3", new Vector3(t.x, 0f, t.y + 0.75f), 180f, mWood, fu);
        }
        // Mesa larga del fondo
        Model("MesaComedor", new Vector3(10.5f, 0f, 14.4f), 0f, tableMat, fu);
        Model("SillaComedor", new Vector3(10.1f, 0f, 13.6f), 0f, mWood, fu);
        Model("SillaComedor", new Vector3(10.9f, 0f, 13.6f), 0f, mWood, fu);
        Model("SillaComedor", new Vector3(10.5f, 0f, 15.2f), 180f, mWood, fu);

        // Cocina en L contra las paredes sur y este
        Model("CocinaCompleta", new Vector3(19.175f, 0f, 2.405f), -90f, mCounter, fu, true);
        NoCollider(Box("Salpicadero", 16.43f, 0.08f, 21.92f, 0.095f, 0.92f, 0.63f, wallTiles));
        NoCollider(Box("Salpicadero", 21.905f, 0.08f, 21.92f, 4.73f, 0.92f, 0.63f, wallTiles));
        Model("Horno", new Vector3(15.2f, 0f, 0.47f), 0f, mWhite, fu);
        OpenableModel("HeladeraAbrible", "Heladera", new Vector3(14.46f, 0f, 7.45f), 90f, mWhite, fu);
        OpenableModel("CocinaHorno", "Horno", new Vector3(17.93f, 0f, 0.40f), 0f, mWhite, fu);   // en el hueco bajo la campana
        RellenoMesada(17.31f, 17.55f);
        RellenoMesada(18.31f, 18.55f);
        Box("Lavavajillas", 21.1f, 2.65f, 21.92f, 3.43f, 0f, 0.9f, mMetal);
        Model("MesaDeAcero", new Vector3(17.8f, 0f, 6.0f), 90f, mMetal, fu);

        // Depósito
        Model("Cajon", new Vector3(15.2f, 0f, 15.45f), 0f, mWood, fu);
        Model("Cajon2", new Vector3(16.1f, 0f, 15.45f), 0f, mWood, fu);
        Model("Cajon2", new Vector3(15.2f, 0.52f, 15.45f), 10f, mWood, fu);
        Model("Cajon", new Vector3(21.3f, 0f, 8.6f), 90f, mWood, fu);
        Model("MesaDeAcero", new Vector3(18.6f, 0f, 15.55f), 90f, mMetal, fu);
        OpenableModel("RoperoAbrible", "Ropero", new Vector3(20.8f, 0f, 15.6f), 180f, mDarkWood, fu);

        // Decoración de paredes
        Transform dc = Group("Decoración");
        Material frameGold = Mat("MarcoDorado", new Color(0.72f, 0.56f, 0.26f));
        Material frameBlack = Mat("MarcoNegro", new Color(0.08f, 0.08f, 0.08f));
        Material velvet = Mat("CortinaTerciopelo", new Color(0.42f, 0.08f, 0.10f));
        Material panel = Mat("RevestimientoMadera", new Color(0.30f, 0.19f, 0.12f));
        //   revestimiento de madera en el salón (hasta 0,95 m) con su listón
        NoCollider(Box("Revestimiento", 0.08f, 0.08f, 13.92f, 0.095f, 0f, 0.95f, panel));
        NoCollider(Box("Revestimiento", 0.08f, 15.905f, 13.92f, 15.92f, 0f, 0.95f, panel));
        NoCollider(Box("Revestimiento", 0.08f, 0.095f, 0.095f, 15.905f, 0f, 0.95f, panel));
        NoCollider(Box("Revestimiento", 13.905f, 0.08f, 13.92f, 5.6f, 0f, 0.95f, panel));
        NoCollider(Box("Revestimiento", 13.905f, 6.8f, 13.92f, 10.0f, 0f, 0.95f, panel));
        NoCollider(Box("Revestimiento", 13.905f, 11.2f, 13.92f, 15.92f, 0f, 0.95f, panel));
        NoCollider(Box("Listón", 0.08f, 0.08f, 13.92f, 0.115f, 0.95f, 0.04f, frameGold));
        NoCollider(Box("Listón", 0.08f, 15.885f, 13.92f, 15.92f, 0.95f, 0.04f, frameGold));
        NoCollider(Box("Listón", 0.08f, 0.115f, 0.115f, 15.885f, 0.95f, 0.04f, frameGold));
        NoCollider(Box("Listón", 13.885f, 0.08f, 13.92f, 5.6f, 0.95f, 0.04f, frameGold));
        NoCollider(Box("Listón", 13.885f, 6.8f, 13.92f, 10.0f, 0.95f, 0.04f, frameGold));
        NoCollider(Box("Listón", 13.885f, 11.2f, 13.92f, 15.92f, 0.95f, 0.04f, frameGold));
        //   salón
        Ventana(dc, 2.0f, 1.55f, 0f, 'N', 1.3f, 1.2f, velvet);
        Ventana(dc, 8.0f, 1.55f, 0f, 'N', 1.3f, 1.2f, velvet);
        Cuadro(dc, "foto_muelle", 0f, 1.65f, 4.2f, 'E', 0.6f, 0.5f, frameBlack, 0.04f);
        Cuadro(dc, "cuadro_mar", 0f, 1.7f, 8.8f, 'E', 1.05f, 0.7f, frameGold);
        Cuadro(dc, "cuadro_barco", 0f, 1.7f, 12.8f, 'E', 0.56f, 0.7f, frameGold);
        Cuadro(dc, "cuadro_retrato", 3.5f, 1.7f, 16f, 'S', 0.48f, 0.6f, frameGold);
        Cuadro(dc, "pizarra_menu", 7.6f, 1.6f, 16f, 'S', 1.2f, 0.8f, mWood, 0.06f);
        Cuadro(dc, "cuadro_paisaje", 14f, 1.7f, 8.4f, 'W', 1.05f, 0.7f, frameGold);
        Reloj(dc, 14f, 2.0f, 13.6f, 'W', 0.4f);
        Cartel(dc, "cartel_no_fumar", 14f, 1.6f, 15.2f, 'W', 0.28f, 0.35f);
        //   cocina
        Cartel(dc, "cartel_lavarse_manos", 14f, 1.5f, 1.6f, 'E', 0.32f, 0.4f);
        Reloj(dc, 19.6f, 2.0f, 8f, 'S', 0.34f);
        Extintor(dc, 15.3f, 8f, 'S');
        Repisa(dc, 18.6f, 1.65f, 8f, 'S', 1.0f, 3);
        //   depósito
        TableroElectrico(dc, 20.0f, 1.5f, 8f, 'N');
        Cartel(dc, "cartel_no_fumar", 15.6f, 1.75f, 16f, 'S', 0.28f, 0.35f);
        Extintor(dc, 14f, 14.4f, 'E');
        Cartel(dc, "calendario", 14f, 1.5f, 12.6f, 'E', 0.3f, 0.45f);

        // Luces
        PointLight("Lámpara salón", new Vector3(3.5f, 2.5f, 4.0f), new Color(1f, 0.72f, 0.48f), 1.3f, 9f);
        PointLight("Lámpara salón 2", new Vector3(9.0f, 2.5f, 7.0f), new Color(1f, 0.72f, 0.48f), 1.2f, 9f);
        PointLight("Lámpara salón 3", new Vector3(3.5f, 2.5f, 12.0f), new Color(1f, 0.72f, 0.48f), 1.2f, 9f);
        PointLight("Lámpara salón 4", new Vector3(9.5f, 2.5f, 12.5f), new Color(1f, 0.72f, 0.48f), 1.2f, 9f);
        PointLight("Neón de la barra", new Vector3(12.0f, 2.0f, 0.6f), new Color(1f, 0.35f, 0.65f), 0.7f, 4.5f);
        PointLight("Luz cocina", new Vector3(18.0f, 2.5f, 4.0f), new Color(0.79f, 0.86f, 1f), 1.5f, 9f);
        Light flicker = PointLight("Luz depósito (parpadea)", new Vector3(18.0f, 2.5f, 12.0f), new Color(0.91f, 0.93f, 1f), 1.1f, 9f);
        Light siren = PointLight("Luz de sirena", new Vector3(23.5f, 1.6f, 12f), Color.red, 0f, 9f);

        // Manchas del piso (23 visibles + 4 ocultas)
        Transform st = Group("Manchas");
        Vector2[] visible = {
            // salón
            new Vector2(3.5f, 4.2f), new Vector2(6.5f, 4.2f), new Vector2(3.5f, 8.8f), new Vector2(9.5f, 7.8f),
            new Vector2(4.0f, 12.8f), new Vector2(6.8f, 13.0f), new Vector2(9.6f, 12.6f), new Vector2(1.0f, 9.0f),
            new Vector2(12.5f, 7.6f), new Vector2(12.8f, 14.5f), new Vector2(9.3f, 3.2f), new Vector2(6.6f, 0.6f),
            // detrás de la barra
            new Vector2(12.4f, 2.2f), new Vector2(13.6f, 1.0f),
            // cocina
            new Vector2(15.5f, 4.5f), new Vector2(17.0f, 2.2f), new Vector2(19.0f, 3.0f), new Vector2(15.6f, 6.3f),
            // depósito
            new Vector2(15.5f, 9.8f), new Vector2(18.0f, 11.0f), new Vector2(20.0f, 13.6f), new Vector2(17.2f, 14.2f), new Vector2(20.5f, 9.6f)
        };
        for (int i = 0; i < visible.Length; i++) FloorStain(st, visible[i], i, false);
        Vector2[] hidden = { new Vector2(2.5f, 13.0f), new Vector2(11.8f, 6.6f), new Vector2(17.5f, 3.8f), new Vector2(19.0f, 12.5f) };
        for (int i = 0; i < hidden.Length; i++) FloorStain(st, hidden[i], i + 7, true);

        // Manchas de esponja (7)
        MakeStain(st, new Vector3(5.0f, 1.3f, 0.09f), Quaternion.Euler(0f, 180f, 0f), 0.6f, false, true);    // pared del salón
        MakeStain(st, new Vector3(11.15f, 1.12f, 4.55f), Quaternion.Euler(90f, 10f, 0f), 0.4f, false, true);  // barra
        MakeStain(st, new Vector3(2.0f, 0.775f, 2.0f), Quaternion.Euler(90f, 50f, 0f), 0.35f, false, true);  // mesa
        MakeStain(st, new Vector3(8.0f, 0.775f, 6.5f), Quaternion.Euler(90f, -30f, 0f), 0.35f, false, true); // mesa
        MakeStain(st, new Vector3(14.09f, 1.3f, 4.4f), Quaternion.Euler(0f, -90f, 0f), 0.6f, false, true);   // pared de la cocina
        MakeStain(st, new Vector3(18.2f, 0.905f, 6.0f), Quaternion.Euler(90f, 70f, 0f), 0.35f, false, true); // mesa de acero
        MakeStain(st, new Vector3(17.0f, 1.2f, 15.91f), Quaternion.Euler(0f, 0f, 0f), 0.6f, false, true);    // pared del depósito

        // Objetos fuera de lugar (8)
        Transform ms = Group("Desorden");
        Material pot = Mat("Olla", new Color(0.25f, 0.26f, 0.28f));
        Material lampMat = Mat("Lampara", new Color(0.86f, 0.80f, 0.66f));
        MakeMessyModel(ms, "La mesa 5", "MesaRestaurante", tableMat, new Vector3(5.6f, 0.41f, 6.6f), new Vector3(0f, 0f, 90f), new Vector3(5.0f, 0f, 6.5f), 0f);
        MakeMessyModel(ms, "La silla", "Silla3", mWood, new Vector3(4.0f, 0.32f, 7.6f), new Vector3(-90f, 35f, 0f), new Vector3(5.0f, 0f, 5.75f), 0f);
        MakeMessyModel(ms, "La silla", "Silla2", mWood, new Vector3(6.6f, 0.26f, 5.4f), new Vector3(-90f, -20f, 0f), new Vector3(5.0f, 0f, 7.25f), 180f);
        MakeMessyModel(ms, "El taburete", "Taburete", mMetal, new Vector3(12.0f, 0.26f, 6.4f), new Vector3(0f, 20f, 90f), new Vector3(12.75f, 0f, 5.25f), 0f);
        MakeMessyModel(ms, "La botella", "Botella", bottleGreen, new Vector3(9.8f, 0.037f, 5.6f), new Vector3(0f, 0f, 90f), new Vector3(10.15f, 1.1f, 4.55f), 0f);
        MakeMessyModel(ms, "La botella", "Botella2", bottleAmber, new Vector3(13.4f, 0.037f, 6.8f), new Vector3(0f, 50f, 90f), new Vector3(10.75f, 1.1f, 4.55f), 0f);
        MakeMessyModel(ms, "La olla", "Olla", pot, new Vector3(15.8f, 0.13f, 2.6f), new Vector3(0f, 0f, 90f), new Vector3(15.2f, 0.9f, 0.47f), 0f);
        MakeMessyModel(ms, "La lámpara de pie", "LamparaDePie", lampMat, new Vector3(2.0f, 0.23f, 13.0f), new Vector3(0f, 0f, 90f), new Vector3(0.5f, 0f, 15.45f), 0f);

        // Agua: 3 baldes y el fregadero de la cocina
        MakeBucket(new Vector3(0.6f, 0f, 0.6f));
        MakeBucket(new Vector3(9.0f, 0f, 15.5f));
        MakeBucket(new Vector3(14.6f, 0f, 9.2f));
        MakeSink(new Vector3(19.7f, 0.918f, 0.4f));   // sobre la mesada (antes quedaba colgando en la punta)

        // Pruebas (10)
        Transform ev = Group("Pruebas");
        Color brass = new Color(0.79f, 0.63f, 0.24f);
        MakeEvidence(ev, "Casquillo", new Vector3(5.5f, 0.03f, 5.0f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, 0, 90), brass);
        MakeEvidence(ev, "Casquillo", new Vector3(11.95f, 1.13f, 4.55f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, 40, 90), brass);
        MakeEvidence(ev, "Cuchillo de cocina", new Vector3(17.6f, 0.92f, 6.0f), PrimitiveType.Cube, new Vector3(0.3f, 0.015f, 0.04f), Quaternion.Euler(0, 25, 0), new Color(0.8f, 0.82f, 0.85f));
        MakeEvidence(ev, "Billetera del comprador", new Vector3(7.8f, 0.015f, 8.0f), PrimitiveType.Cube, new Vector3(0.2f, 0.03f, 0.12f), Quaternion.Euler(0, 60, 0), new Color(0.12f, 0.10f, 0.09f));
        MakeEvidence(ev, "Encendedor de oro", new Vector3(8.0f, 0.81f, 11.0f), PrimitiveType.Cube, new Vector3(0.04f, 0.07f, 0.02f), Quaternion.identity, new Color(0.92f, 0.75f, 0.3f));
        MakeEvidence(ev, "Botella rota", new Vector3(3.2f, 0.04f, 9.0f), PrimitiveType.Cylinder, new Vector3(0.08f, 0.12f, 0.08f), Quaternion.Euler(0, 0, 90), new Color(0.18f, 0.42f, 0.26f));
        MakeEvidence(ev, "Celular del comprador", new Vector3(16.5f, 0.015f, 10.5f), PrimitiveType.Cube, new Vector3(0.08f, 0.012f, 0.16f), Quaternion.Euler(0, -30, 0), new Color(0.1f, 0.1f, 0.12f));
        MakeEvidence(ev, "Sombrero de fieltro", new Vector3(20.0f, 0.05f, 2.0f), PrimitiveType.Cylinder, new Vector3(0.32f, 0.05f, 0.32f), Quaternion.identity, new Color(0.22f, 0.2f, 0.18f));
        MakeEvidence(ev, "Reloj de bolsillo", new Vector3(12.2f, 0.015f, 8.2f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.008f, 0.06f), Quaternion.identity, new Color(0.85f, 0.7f, 0.3f));
        MakeEvidence(ev, "Servilleta con labial", new Vector3(2.0f, 0.775f, 6.5f), PrimitiveType.Cube, new Vector3(0.15f, 0.005f, 0.15f), Quaternion.Euler(0, 20, 0), new Color(0.95f, 0.92f, 0.9f));

        // Cuerpos (2): el guardaespaldas en el salón y el comprador en la cocina
        Transform bd = Group("Cuerpos");
        MakeBodyPosed(bd, "El guardaespaldas", new Vector3(8.0f, 0f, 5.72f), 0f, "silla", 0.05f);     // en la silla de la mesa 5
        MakeBodyPosed(bd, "El comprador", new Vector3(20.3f, 0f, 7.55f), 180f, "pared", 0.0f);         // contra la pared de la cocina

        // Documento secreto: caja de fósforos sobre la barra
        MakeDoc("Documento: caja de fósforos", new Vector3(10.05f, 1.115f, 2.5f), Quaternion.Euler(0f, 15f, 0f),
            new Vector3(0.1f, 0.03f, 0.06f), PrimitiveType.Cube, new Color(0.62f, 0.17f, 0.145f),
            Lore.Docs[1].title, Lore.Docs[1].body, Lore.Docs[1].note, "CajaDeFosforos");

        // Jugador y reglas del nivel 2
        MakePlayer(new Vector3(21.2f, 0.05f, 12f), -90f);
        GameManager gm = MakeGameManager(siren, flicker);
        gm.requiredClean = 0.9f;   // con menos, la policía te captura
        Transform rooms = Group("Cuartos");
        MakeRoom(rooms, "Salón", "el", 0f, 0f, 14f, 16f);
        MakeRoom(rooms, "Cocina", "la", 14f, 0f, 22f, 8f);
        MakeRoom(rooms, "Depósito", "el", 14f, 8f, 22f, 16f);
        gm.levelNumber = 2;
        gm.levelTitle = "La Gaviota";
        gm.startMinutes = 150; // 2:30
        gm.totalTime = 720f;   // 12 minutos
        gm.basePay = 900;
        gm.nextScene = "Nivel3_LaCasaDelLago";
        gm.recommendations = new[]
        {
            "S:2|Hay manchas que solo se ven con luz ultravioleta: las necesitas para las 3 estrellas.",
            "S:0|Son 34 manchas en 12 minutos: un trapeador mejor ahorra mucho tiempo.",
        };
        gm.callText =
            "—Buen trabajo la otra noche, señor Arce. Restaurante La Gaviota, muelle 4. Entre por la puerta trasera.\n\n" +
            "Una reunión de negocios terminó mal y dos invitados no se van a ir caminando: súbalos a su camioneta. " +
            "El salón, la barra, la cocina: todo debe quedar como un lunes por la mañana. La policía pasa a las 2:42.";
        gm.arrestPlace = "Restaurante La Gaviota, muelle 4";
        gm.introLines = new[]
        {
            "Buen trabajo la otra noche, señor Arce. Tengo otro encargo.",
            "Restaurante La Gaviota, muelle 4. Una reunión de negocios terminó mal.",
            "Dos invitados no se van a ir caminando. Uno sigue sentado a su mesa, en el salón. El otro, en la cocina, contra la pared.",
            "Los dos van a mi camioneta: puerta trasera, por el depósito.",
            "El salón, la barra, la cocina: todo como un lunes por la mañana. Si guardó dinero, en la tablet [Tab] hay herramientas que le pueden servir.",
            "La policía pasa a las 2:42. Noventa por ciento, ningún cuerpo, ninguna prueba. Ya conoce las reglas.",
            "Y señor Arce... no lea lo que no le corresponde. Tic, tac.",
        };
        gm.winStory =
            "En la camioneta espera otro sobre con el reloj dibujado. Esta vez la nota dice: «Usted ve demasiado, señor Arce. Mire menos y limpie más».\n\n" +
            "Por el retrovisor, un auto con las luces apagadas lo sigue hasta su casa.\n\n" +
            "A la mañana, el diario: «El comisario Ferrán pide licencia y se retira unos días a su casa del lago».";
        gm.docFoundLine = "Tomás compara la caja de fósforos con el sobre. El mismo reloj. El Relojero estuvo en esa mesa, y Ferrán también: «A. F.», como en el libro de cuentas.";
        gm.docMissedLine = "Algo en ese restaurante no cuadraba. Tal vez se le pasó algo sobre la barra.";

        Save(scene, Scene2);
    }

    // ---------- Nivel 3: La casa del lago (casa de dos pisos, 16 x 12 m, y el muelle) ----------
    // Planta baja: Living (0-9, 0-7) · Comedor (9-16, 0-6) · Cocina (9-16, 6-12) · Recibidor con la
    // escalera (0-4, 7-12) · Baño (4-9, 7-9,4) · Lavadero (4-9, 9,4-12, con el tablero de luz).
    // Planta alta (y = 3, solo sobre x 0-9): Dormitorio (0-9, 0-7) · Pasillo (0-4, 7-12) · Estudio (4-9, 7-12).
    // Afuera: porche al sur, camino de barro hasta el muelle (z = -22) donde espera la camioneta.

    const float F2 = 3.0f;   // altura del piso de arriba

    // Corre hacia arriba todo lo que se cree dentro de "build" (paredes y puertas del piso de arriba)
    static void Up(float dy, System.Action build)
    {
        int before = level.childCount;
        build();
        for (int i = before; i < level.childCount; i++) level.GetChild(i).position += Vector3.up * dy;
    }

    static void MakeRoomY(Transform parent, string name, string article, float x1, float z1, float x2, float z2, float y1, float y2)
    {
        MakeRoom(parent, name, article, x1, z1, x2, z2);
        Room r = parent.Find("Cuarto: " + name).GetComponent<Room>();
        r.yMin = y1; r.yMax = y2;
    }

    static void FloorStainY(Transform parent, float x, float z, float y, int i, bool hidden)
    {
        float size = 0.55f + ((i * 37) % 50) / 100f;
        MakeStain(parent, new Vector3(x, y + (hidden ? 0.014f : 0.012f), z), Quaternion.Euler(90f, i * 75f, 0f), size, hidden);
    }

    // Mueble angosto con tapa (para tapar huecos de la cocina), con la manija hacia "front"
    static void RellenoMesadaZ(float x1, float x2, float z1, float z2, bool frontAtZ1)
    {
        LoadModelMats();
        ModelMat mm;
        Material front = modelMats.TryGetValue("Color_M08", out mm) ? ModelMaterial(mm) : mDarkWood;
        Material top = modelMats.TryGetValue("Color_M03", out mm) ? ModelMaterial(mm) : mMetal;
        Box("Relleno mesada", x1, z1, x2, z2, 0f, 0.92f, front);
        Box("Relleno mesada (tapa)", x1, z1, x2, z2, 0.92f, 0.03f, top);
        float hz = frontAtZ1 ? z1 : z2;
        NoCollider(Box("Relleno mesada (manija)", (x1 + x2) / 2f - 0.01f, hz - 0.01f, (x1 + x2) / 2f + 0.01f, hz + 0.01f, 0.55f, 0.25f, mMetal));
    }

    static void BuildLevel3()
    {
        var scene = Begin("La casa del lago");
        mWall = TexMat("ParedCabana", Wallpaper("PapelCabana", new Color(0.50f, 0.43f, 0.33f), new Color(0.45f, 0.38f, 0.29f)), 0.05f);
        mZocalo = Mat("ZocaloCabana", new Color(0.26f, 0.18f, 0.12f));
        mMoldura = Mat("MolduraCabana", new Color(0.70f, 0.62f, 0.50f));

        Material floorLiving = TexMat("PisoLivingLago", Planks("MaderaLivingLago", new Color(0.46f, 0.32f, 0.21f), 21), 0.25f);
        Material floorUp = TexMat("PisoArribaLago", Planks("MaderaArribaLago", new Color(0.40f, 0.28f, 0.19f), 22), 0.22f);
        Material floorTile = TexMat("PisoCocinaLago", Tiles("BaldosaLago", new Color(0.70f, 0.66f, 0.58f), new Color(0.40f, 0.37f, 0.33f), 3, 23), 0.3f);
        Material floorBath = TexMat("PisoBanoLago", Tiles("AzulejoLago", new Color(0.62f, 0.74f, 0.72f), new Color(0.42f, 0.48f, 0.47f), 5, 24), 0.35f);
        Material floorWash = TexMat("PisoLavadero", Concrete("CementoLavadero", new Color(0.42f, 0.42f, 0.40f), 25, 0.15f), 0.1f);
        Material siding = TexMat("RevestimientoCabana", Planks("TablasCabana", new Color(0.30f, 0.22f, 0.16f), 26), 0.15f);
        Material grass = TexMat("PastoLago", Concrete("PastoLago", new Color(0.13f, 0.18f, 0.10f), 27, 0.25f), 0.2f);
        Material mud = TexMat("BarroLago", Concrete("BarroLago", new Color(0.20f, 0.14f, 0.09f), 28, 0.3f), 0.6f);
        Material gravel = TexMat("RipioLago", Concrete("RipioLago", new Color(0.33f, 0.32f, 0.30f), 29, 0.35f), 0.15f);
        Material deck = TexMat("TablasMuelle", Planks("MaderaMuelle", new Color(0.30f, 0.23f, 0.16f), 30), 0.2f);
        Material stone = TexMat("PiedraChimenea", Concrete("PiedraChimenea", new Color(0.42f, 0.40f, 0.37f), 31, 0.4f), 0.1f);
        Material lake = Mat("AguaLago", new Color(0.02f, 0.035f, 0.05f));
        if (lake.HasProperty("_Smoothness")) lake.SetFloat("_Smoothness", 0.92f);
        Material soot = Mat("Hollin", new Color(0.04f, 0.035f, 0.03f));
        Material roof = Mat("TechoChapa", new Color(0.18f, 0.16f, 0.15f));
        Material sofa = Mat("SofaLago", new Color(0.36f, 0.24f, 0.17f));
        Material rug = Mat("AlfombraLago", new Color(0.42f, 0.18f, 0.14f));
        Material ceramic = Mat("Ceramica", new Color(0.90f, 0.92f, 0.93f));
        Material mirror = Mat("Espejo", new Color(0.62f, 0.72f, 0.80f));
        Material felpudo = Mat("Felpudo", new Color(0.36f, 0.26f, 0.15f));
        Material lampGlow = Mat("LamparaTechoLago", new Color(1f, 0.86f, 0.62f));
        if (lampGlow.HasProperty("_EmissionColor")) { lampGlow.EnableKeyword("_EMISSION"); lampGlow.SetColor("_EmissionColor", new Color(1f, 0.82f, 0.55f) * 1.6f); }
        Material rail = Mat("BarandaMadera", new Color(0.30f, 0.20f, 0.13f));

        // ---------- Terreno, lago y muelle ----------
        Box("Pasto", -30, -24, 46, 40, -0.2f, 0.2f, grass);
        Box("Lago", -30, -70, 46, -24, -0.6f, 0.25f, lake);
        Box("Orilla", -30, -24.4f, 46, -24f, -0.35f, 0.3f, mud);
        NoCollider(Box("Camino de barro", 3.5f, -22.5f, 5.7f, -2.1f, -0.1f, 0.106f, mud));
        NoCollider(Box("Ripio", 2f, -24f, 14f, -19.6f, -0.1f, 0.108f, gravel));
        Box("Muelle", 3.2f, -34f, 6.0f, -24f, 0.02f, 0.12f, deck);
        for (float pz = -33.5f; pz < -24f; pz += 2.4f)
            foreach (float px in new[] { 3.3f, 5.9f })
                Box("Pilote", px - 0.1f, pz - 0.1f, px + 0.1f, pz + 0.1f, -0.8f, 1.1f, mDarkWood);

        // ---------- Casa: pisos, losa del piso de arriba y techos ----------
        Box("Piso living", 0, 0, 9, 7, -0.1f, 0.1f, floorLiving);
        Box("Piso comedor", 9, 0, 16, 6, -0.1f, 0.1f, floorLiving);
        Box("Piso cocina", 9, 6, 16, 12, -0.1f, 0.1f, floorTile);
        Box("Piso recibidor", 0, 7, 4, 12, -0.1f, 0.1f, floorLiving);
        Box("Piso baño", 4, 7, 9, 9.4f, -0.1f, 0.1f, floorBath);
        Box("Piso lavadero", 4, 9.4f, 9, 12, -0.1f, 0.1f, floorWash);
        // losa con el hueco de la escalera (x 0,08-1,45, z 7,3-11,3)
        Box("Losa", 0, 0, 9, 7.3f, 2.7f, 0.3f, floorUp);
        Box("Losa", 1.45f, 7.3f, 9, 12, 2.7f, 0.3f, floorUp);
        Box("Losa", 0, 11.3f, 1.45f, 12, 2.7f, 0.3f, floorUp);
        NoCollider(Box("Cielorraso", 0, 0, 9, 7.3f, 2.68f, 0.02f, mCeiling));
        NoCollider(Box("Cielorraso", 1.45f, 7.3f, 9, 12, 2.68f, 0.02f, mCeiling));
        Box("Techo planta baja", 9, 0, 16, 12, WallH, 0.1f, mCeiling);
        Box("Techo planta alta", 0, 0, 9, 12, F2 + WallH, 0.1f, mCeiling);
        Box("Techo exterior", 8.9f, -0.15f, 16.15f, 12.15f, WallH + 0.1f, 0.08f, roof);
        Box("Techo exterior", -0.15f, -0.15f, 9.15f, 12.15f, F2 + WallH + 0.1f, 0.08f, roof);

        // ---------- Paredes de la planta baja ----------
        Wall(0, 0, 4.0f, 0); Wall(5.2f, 0, 16, 0);          // frente (puerta principal)
        Wall(0, 12, 16, 12); Wall(0, 0, 0, 12); Wall(16, 0, 16, 12);
        Wall(9, 0, 9, 1.0f); Wall(9, 2.6f, 9, 12);           // living | comedor (arco), cocina, baño, lavadero
        Box("Dintel", 9 - WallT, 1.0f, 9 + WallT, 2.6f, 2.15f, WallH - 2.15f, mWall);
        Wall(9, 6, 12, 6); Wall(13.2f, 6, 16, 6);            // comedor | cocina (arco)
        Box("Dintel", 12, 6 - WallT, 13.2f, 6 + WallT, 2.15f, WallH - 2.15f, mWall);
        Wall(0, 7, 2.0f, 7); Wall(3.2f, 7, 9, 7);            // living | recibidor (arco) y baño
        Box("Dintel", 2.0f, 7 - WallT, 3.2f, 7 + WallT, 2.15f, WallH - 2.15f, mWall);
        Wall(4, 7, 4, 7.8f); Wall(4, 8.8f, 4, 10.2f); Wall(4, 11.2f, 4, 12);   // recibidor | baño y lavadero
        Wall(4, 9.4f, 9, 9.4f);                              // baño | lavadero
        DoorAt(false, 0f, 4.0f, 5.2f);                       // puerta principal (por acá entra la policía)
        DoorAt(true, 4f, 7.8f, 8.8f);                        // baño
        DoorAt(true, 4f, 10.2f, 11.2f);                      // lavadero
        // Revestimiento de madera por fuera
        foreach (Vector4 r in new[] { new Vector4(-0.2f, -0.2f, 4.0f, -0.08f), new Vector4(5.2f, -0.2f, 16.2f, -0.08f), new Vector4(-0.2f, 12.08f, 16.2f, 12.2f), new Vector4(-0.2f, -0.2f, -0.08f, 12.2f), new Vector4(16.08f, -0.2f, 16.2f, 12.2f) })
            NoCollider(Box("Revestimiento", r.x, r.y, r.z, r.w, 0f, WallH + 0.1f, siding));
        foreach (Vector4 r in new[] { new Vector4(-0.2f, -0.2f, 9.08f, -0.08f), new Vector4(-0.2f, 12.08f, 9.08f, 12.2f), new Vector4(-0.2f, -0.2f, -0.08f, 12.2f), new Vector4(9.08f, -0.2f, 9.2f, 12.2f) })
            NoCollider(Box("Revestimiento", r.x, r.y, r.z, r.w, WallH, F2 + WallH - WallH + 0.1f, siding));
        NoCollider(Box("Revestimiento", 4.0f, -0.2f, 5.2f, -0.08f, 2.15f, WallH - 2.05f, siding));
        // Límites invisibles del terreno
        foreach (Vector4 r in new[] { new Vector4(-22f, -36f, 34f, -35f), new Vector4(-22f, 28f, 34f, 29f), new Vector4(-23f, -36f, -22f, 29f), new Vector4(34f, -36f, 35f, 29f) })
            Box("Límite", r.x, r.y, r.z, r.w, -1f, 6f, mWall).GetComponent<Renderer>().enabled = false;

        // ---------- Escalera (recibidor, contra la pared oeste): sube de z 11,3 a z 7,3 ----------
        Material stairMat = TexMat("EscaleraMadera", Planks("MaderaEscalera", new Color(0.36f, 0.25f, 0.17f), 32), 0.25f);
        for (int k = 0; k < 15; k++)
        {
            float zA = 11.3f - (k + 1) * (4f / 15f), zB = 11.3f - k * (4f / 15f);
            NoCollider(Box("Escalón", 0.08f, zA, 1.4f, zB, 0f, (k + 1) * 0.2f, stairMat));
        }
        {
            var ramp = new GameObject("Rampa escalera");
            ramp.transform.SetParent(level);
            ramp.transform.position = new Vector3(0.74f, 1.5f, 9.3f);
            ramp.transform.rotation = Quaternion.Euler(Mathf.Atan2(3f, 4f) * Mathf.Rad2Deg, 0f, 0f);
            var rc = ramp.AddComponent<BoxCollider>();
            rc.size = new Vector3(1.32f, 0.06f, 5.2f);
        }
        Box("Pared de la escalera", 1.42f, 7.3f, 1.48f, 10.8f, 0f, 2.7f, mWall);          // abajo
        Box("Baranda", 1.42f, 8.4f, 1.48f, 11.3f, F2, 0.95f, rail);                        // arriba, junto al hueco
        Box("Baranda", 0.08f, 11.27f, 1.48f, 11.33f, F2, 0.95f, rail);
        NoCollider(Box("Pasamanos", 1.40f, 8.4f, 1.50f, 11.3f, F2 + 0.95f, 0.05f, mDarkWood));

        // ---------- Paredes de la planta alta ----------
        Up(F2, () =>
        {
            Wall(0, 0, 9, 0); Wall(0, 12, 9, 12); Wall(0, 0, 0, 12); Wall(9, 0, 9, 12);
            Wall(0, 7, 2.4f, 7); Wall(3.4f, 7, 9, 7);                 // dormitorio | pasillo y estudio
            Wall(4, 7, 4, 8.0f); Wall(4, 9.0f, 4, 12);               // pasillo | estudio
            DoorAt(false, 7f, 2.4f, 3.4f);                            // dormitorio
            DoorAt(true, 4f, 8.0f, 9.0f);                             // estudio
        });

        // ---------- Porche y felpudo ----------
        Box("Porche", 2.6f, -2.1f, 6.6f, 0f, -0.1f, 0.16f, deck);
        foreach (float px in new[] { 2.7f, 6.5f }) Box("Poste del porche", px - 0.07f, -2.05f, px + 0.07f, -1.91f, 0.06f, 2.6f, mDarkWood);
        Box("Alero del porche", 2.5f, -2.2f, 6.7f, 0f, 2.66f, 0.08f, roof);
        NoCollider(Box("Felpudo", 4.1f, -1.0f, 5.1f, -0.3f, 0.06f, 0.012f, felpudo));
        var fz = new GameObject("Zona: felpudo");
        fz.transform.SetParent(level);
        fz.transform.position = new Vector3(4.6f, 0.07f, -0.65f);
        var fzp = fz.AddComponent<ZonaPiso>(); fzp.felpudo = true; fzp.size = new Vector2(1.0f, 0.7f);
        var mz = new GameObject("Zona: barro");
        mz.transform.SetParent(level);
        mz.transform.position = new Vector3(4.6f, 0f, -12.2f);
        var mzp = mz.AddComponent<ZonaPiso>(); mzp.felpudo = false; mzp.size = new Vector2(18f, 20f);

        // ---------- Camioneta en el muelle: la puerta trasera es la "salida" ----------
        Transform fu = Group("Muebles");
        if (HasModel("CamionetaArce"))
        {
            GameObject vanGo = Model("CamionetaArce", new Vector3(8.6f, 0f, -21.8f), 90f, mWhite, fu);
            GlowModelMats(vanGo, 1.6f, "Cam_Faro", "Cam_Luz_Trasera");
        }
        else Box("Camioneta", 5.5f, -22.8f, 11.5f, -20.8f, 0.4f, 1.9f, mWhite);
        {
            GameObject back = Box("Puerta trasera de la camioneta", 5.38f, -22.7f, 5.48f, -20.9f, 0.35f, 1.7f, mDarkWood);
            back.GetComponent<Renderer>().enabled = false;
            ExitDoor ex = back.AddComponent<ExitDoor>();
            ex.policeEntry = false;
        }
        PointLight("Luz de la camioneta", new Vector3(4.6f, 1.6f, -21.8f), new Color(1f, 0.9f, 0.7f), 0.8f, 5f);
        if (HasModel("AutoSedan")) Model("AutoSedan", new Vector3(12.4f, 0f, -6.5f), 160f, mWhite, fu);   // el auto del comisario
        if (HasModel("Farol"))
        {
            GameObject fl = Model("Farol", new Vector3(6.6f, 0.14f, -24.6f), 180f, mMetal, fu);
            GlowModelMats(fl, 2.2f, "Ed_FarolLuz", "Ed_FarolVidrio");
            PointLight("Luz del muelle", new Vector3(6.6f, 4.3f, -25.65f), new Color(1f, 0.78f, 0.5f), 1.8f, 14f);
        }
        if (HasModel("Pino"))
        {
            var rp = new System.Random(33);
            Vector2[] pines = { new Vector2(-4, -3), new Vector2(-6, 4), new Vector2(-5, 11), new Vector2(-3, 17), new Vector2(4, 16), new Vector2(11, 17),
                                new Vector2(19, 13), new Vector2(20, 5), new Vector2(19, -3), new Vector2(17, -12), new Vector2(-2, -10), new Vector2(-6, -16),
                                new Vector2(13, -15), new Vector2(23, -8), new Vector2(-9, -5), new Vector2(-10, 8), new Vector2(26, 2), new Vector2(15, 22) };
            foreach (Vector2 pz in pines)
            {
                GameObject t = Model("Pino", new Vector3(pz.x, 0f, pz.y), (float)rp.NextDouble() * 360f, mDarkWood, fu);
                float sc = 0.85f + (float)rp.NextDouble() * 0.5f;
                t.transform.localScale = new Vector3(sc, sc * (0.9f + (float)rp.NextDouble() * 0.3f), sc);
            }
        }

        // ---------- Muebles: planta baja ----------
        //   living con chimenea (pared oeste)
        Box("Chimenea", 0.0f, 2.5f, 0.55f, 4.5f, 0f, 1.25f, stone);
        NoCollider(Box("Hogar", 0.5f, 2.95f, 0.58f, 4.05f, 0.12f, 0.8f, soot));
        Box("Repisa de la chimenea", 0.0f, 2.35f, 0.68f, 4.65f, 1.25f, 0.1f, mDarkWood);
        Box("Chimenea (tiro)", 0.0f, 2.85f, 0.42f, 4.15f, 1.35f, WallH - 1.35f, stone);
        Model("Sofa", new Vector3(3.3f, 0f, 3.5f), -90f, sofa, fu);
        Model("Alfombra", new Vector3(2.1f, 0.006f, 3.5f), 90f, rug, fu);
        Model("MesaDeCentro", new Vector3(1.9f, 0f, 3.5f), 0f, mWood, fu);
        Model("MuebleTV", new Vector3(8.62f, 0f, 4.6f), -90f, mDarkWood, fu);
        Model("Biblioteca", new Vector3(8.0f, 0f, 0.25f), 0f, mWood, fu);
        Model("LamparaDePie", new Vector3(3.9f, 0f, 5.7f), 0f, mMetal, fu);
        MakeBucket(new Vector3(7.9f, 0f, 6.3f));
        //   comedor
        Model("MesaComedor", new Vector3(12.5f, 0f, 3.0f), 0f, mWood, fu);
        Model("SillaComedor", new Vector3(12.1f, 0f, 2.28f), 0f, mWood, fu);
        Model("SillaComedor", new Vector3(12.9f, 0f, 2.28f), 0f, mWood, fu);
        //   cocina (la misma cocina en L del nivel 1, girada contra las paredes norte y oeste)
        Model("CocinaCompleta", new Vector3(11.825f, 0f, 9.595f), 90f, mCounter, fu, true);
        OpenableModel("CocinaHorno", "Horno", new Vector3(13.07f, 0f, 11.60f), 180f, mWhite, fu);
        RellenoMesadaZ(13.45f, 13.69f, 11.28f, 11.9f, true);
        RellenoMesadaZ(12.45f, 12.69f, 11.28f, 11.9f, true);
        Box("Lavavajillas", 9.08f, 8.57f, 9.9f, 9.35f, 0f, 0.9f, mMetal);
        MakeSink(new Vector3(11.0f, 0.918f, 11.6f), 180f);
        OpenableModel("HeladeraAbrible", "Heladera", new Vector3(15.5f, 0f, 11.5f), 180f, mWhite, fu);
        Model("MesaRestaurante", new Vector3(13.0f, 0f, 8.3f), 0f, mWood, fu);
        Model("Silla3", new Vector3(13.0f, 0f, 7.5f), 0f, mWood, fu);
        //   baño
        Model("Inodoro", new Vector3(8.6f, 0f, 8.2f), -90f, ceramic, fu);
        GameObject lav = Model("Lavabo", new Vector3(5.6f, 0.4f, 7.45f), 0f, ceramic, fu);
        Water lw = lav.AddComponent<Water>(); lw.infinite = true; lw.displayLabel = "lavabo";
        Model("Espejo", new Vector3(5.6f, 1.25f, 7.13f), 0f, mirror, fu);
        //   lavadero: pileta, lavarropas, cesto y el tablero de luz
        Box("Mueble de la pileta", 6.75f, 11.4f, 7.65f, 11.92f, 0f, 0.9f, mWhite);
        MakeSink(new Vector3(7.2f, 0.918f, 11.62f), 180f);
        if (HasModel("Lavarropas")) Model("Lavarropas", new Vector3(8.55f, 0f, 11.6f), 180f, mWhite, fu);
        if (HasModel("CestoRopa")) Model("CestoRopa", new Vector3(8.6f, 0f, 9.85f), 180f, mWood, fu);
        {
            var tb = new GameObject("Tablero de luz");
            tb.transform.SetParent(level);
            tb.transform.position = new Vector3(5.6f, 1.5f, 11.86f);
            var bc = tb.AddComponent<BoxCollider>(); bc.size = new Vector3(0.55f, 0.75f, 0.2f);
            Part(tb.transform, PrimitiveType.Cube, Vector3.zero, new Vector3(0.5f, 0.7f, 0.12f), Mat("TableroGris", new Color(0.45f, 0.47f, 0.48f)), "Caja");
            for (int k = 0; k < 6; k++)
                Part(tb.transform, PrimitiveType.Cube, new Vector3(-0.15f + (k % 3) * 0.15f, 0.1f - (k / 3) * 0.16f, -0.07f), new Vector3(0.06f, 0.1f, 0.03f), mDarkWood, "Llave");
            var leverPivot = new GameObject("Palanca");
            leverPivot.transform.SetParent(tb.transform, false);
            leverPivot.transform.localPosition = new Vector3(0f, -0.22f, -0.08f);
            Part(leverPivot.transform, PrimitiveType.Cube, new Vector3(0f, -0.06f, 0f), new Vector3(0.05f, 0.14f, 0.05f), Mat("PalancaRoja", new Color(0.7f, 0.1f, 0.08f)), "Mango");
            var tl = tb.AddComponent<TableroLuz>(); tl.lever = leverPivot.transform;
        }
        MakeBucket(new Vector3(6.1f, 0f, 9.75f));

        // ---------- Muebles: planta alta ----------
        Model("Cama", new Vector3(4.5f, F2, 1.13f), 0f, fabricMat(), fu);
        Model("MesaDeLuz", new Vector3(3.1f, F2, 0.36f), 0f, mWood, fu);
        Model("MesaDeLuz", new Vector3(5.9f, F2, 0.36f), 0f, mWood, fu);
        OpenableModel("RoperoAbrible", "Ropero", new Vector3(8.6f, F2, 3.8f), -90f, mWood, fu);
        Model("Alfombra", new Vector3(4.5f, F2 + 0.006f, 4.0f), 0f, rug, fu);
        MakeBucket(new Vector3(3.3f, F2, 11.45f));
        //   estudio del comisario
        Model("MesaComedor", new Vector3(6.5f, F2, 10.9f), 180f, mDarkWood, fu);        // escritorio
        Model("SillaComedor", new Vector3(6.5f, F2, 10.12f), 0f, mWood, fu);
        Model("Biblioteca", new Vector3(6.5f, F2, 11.75f), 180f, mDarkWood, fu);
        //   caja fuerte (rincón sureste del estudio); la combinación es la hora del reloj: 03:06
        GameObject safeRoot = new GameObject("Caja fuerte");
        safeRoot.transform.SetParent(level);
        safeRoot.transform.position = new Vector3(8.62f, F2, 7.42f);
        safeRoot.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
        {
            Material steel = Mat("AceroCaja", new Color(0.18f, 0.2f, 0.22f));
            Material brass = Mat("BronceCaja", new Color(0.75f, 0.58f, 0.3f));
            var sc = safeRoot.AddComponent<BoxCollider>(); sc.center = new Vector3(0f, 0.33f, 0f); sc.size = new Vector3(0.58f, 0.66f, 0.52f);
            Part(safeRoot.transform, PrimitiveType.Cube, new Vector3(0f, 0.33f, -0.23f), new Vector3(0.56f, 0.66f, 0.04f), steel, "Fondo");
            Part(safeRoot.transform, PrimitiveType.Cube, new Vector3(-0.26f, 0.33f, -0.01f), new Vector3(0.04f, 0.66f, 0.48f), steel, "Lado");
            Part(safeRoot.transform, PrimitiveType.Cube, new Vector3(0.26f, 0.33f, -0.01f), new Vector3(0.04f, 0.66f, 0.48f), steel, "Lado");
            Part(safeRoot.transform, PrimitiveType.Cube, new Vector3(0f, 0.63f, -0.01f), new Vector3(0.56f, 0.06f, 0.48f), steel, "Techo");
            Part(safeRoot.transform, PrimitiveType.Cube, new Vector3(0f, 0.03f, -0.01f), new Vector3(0.56f, 0.06f, 0.48f), steel, "Base");
            Part(safeRoot.transform, PrimitiveType.Cube, new Vector3(0f, 0.33f, -0.205f), new Vector3(0.48f, 0.54f, 0.01f), soot, "Interior");
            var dp = new GameObject("Puerta (bisagra)");
            dp.transform.SetParent(safeRoot.transform, false);
            dp.transform.localPosition = new Vector3(-0.26f, 0.33f, 0.235f);
            Part(dp.transform, PrimitiveType.Cube, new Vector3(0.26f, 0f, 0.0f), new Vector3(0.52f, 0.6f, 0.04f), steel, "Puerta");
            var dial = Part(dp.transform, PrimitiveType.Cylinder, new Vector3(0.26f, 0.08f, 0.03f), new Vector3(0.12f, 0.015f, 0.12f), brass, "Dial");
            dial.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Part(dp.transform, PrimitiveType.Cube, new Vector3(0.40f, -0.08f, 0.03f), new Vector3(0.03f, 0.12f, 0.03f), brass, "Manija");
            var cf = safeRoot.AddComponent<CajaFuerte>();
            cf.code = "0306";
            cf.door = dp.transform;
            MakeDoc("Documento: carpeta roja", new Vector3(8.6f, F2 + 0.075f, 7.42f), Quaternion.Euler(0f, 90f, 0f),
                new Vector3(0.24f, 0.03f, 0.32f), PrimitiveType.Cube, new Color(0.55f, 0.1f, 0.08f),
                Lore.Docs[2].title, Lore.Docs[2].body, Lore.Docs[2].note, "Agenda");
            Transform doc = level.Find("Documento: carpeta roja");
            if (doc) { cf.content = doc.gameObject; doc.gameObject.SetActive(false); }
        }

        // ---------- Decoración ----------
        Transform dc = Group("Decoración");
        Material frameGold = Mat("MarcoDorado", new Color(0.72f, 0.56f, 0.26f));
        Material frameBlack = Mat("MarcoNegro", new Color(0.08f, 0.08f, 0.08f));
        Material curtainA = Mat("CortinaLago", new Color(0.46f, 0.36f, 0.26f));
        Material curtainB = Mat("CortinaLagoAzul", new Color(0.24f, 0.30f, 0.40f));
        Ventana(dc, 2.0f, 1.4f, 0f, 'N', 1.1f, 1.2f, curtainA);
        Ventana(dc, 6.4f, 1.5f, 0f, 'N', 0.8f, 0.6f, null);
        Ventana(dc, 14.4f, 1.4f, 0f, 'N', 1.1f, 1.2f, curtainA);
        Ventana(dc, 16f, 1.4f, 3.0f, 'W', 1.1f, 1.2f, curtainA);
        Ventana(dc, 16f, 1.5f, 9.6f, 'W', 0.9f, 0.9f, null);
        Ventana(dc, 2.0f, F2 + 1.4f, 0f, 'N', 1.0f, 1.1f, curtainB);
        Ventana(dc, 7.0f, F2 + 1.4f, 0f, 'N', 1.0f, 1.1f, curtainB);
        Ventana(dc, 9f, F2 + 1.4f, 9.6f, 'W', 0.9f, 1.0f, curtainA);
        Cuadro(dc, "cuadro_mar", 0f, 1.95f, 5.6f, 'E', 0.9f, 0.6f, frameGold);
        Cuadro(dc, "foto_muelle", 0.42f, 1.9f, 3.5f, 'E', 0.5f, 0.4f, frameBlack, 0.03f);
        Cuadro(dc, "cuadro_paisaje", 12.5f, 1.85f, 0f, 'N', 1.0f, 0.65f, frameGold);
        Cuadro(dc, "cuadro_barco", 2.7f, 1.7f, 12f, 'S', 0.5f, 0.65f, frameGold);
        Cuadro(dc, "diploma", 8.25f, F2 + 1.7f, 12f, 'S', 0.44f, 0.33f, frameBlack, 0.03f);
        Cuadro(dc, "cuadro_retrato", 0f, F2 + 1.6f, 9.6f, 'E', 0.44f, 0.55f, frameGold);
        Cuadro(dc, "cuadro_flores", 4.5f, F2 + 1.6f, 0f, 'N', 0.5f, 0.6f, frameBlack);
        Reloj(dc, 4f, F2 + 1.9f, 10.8f, 'E');                 // el reloj del estudio
        Reloj(dc, 16f, 2.0f, 7.4f, 'W', 0.32f);
        Interruptor(dc, 4f, 1.2f, 7.5f, 'W');
        Extintor(dc, 4f, 9.0f, 'W');
        Toallero(dc, 9f, 1.25f, 8.95f, 'W', 0.015f, new Color(0.55f, 0.35f, 0.3f));

        // ---------- Luces de la casa (apagadas hasta subir la palanca) ----------
        var houseLights = new List<Light>();
        Vector3[] lamps = { new Vector3(4.5f, 2.45f, 3.5f), new Vector3(12.5f, 2.45f, 3.0f), new Vector3(12.5f, 2.45f, 9.0f), new Vector3(2.7f, 2.45f, 9.5f),
                            new Vector3(6.5f, 2.45f, 8.2f), new Vector3(6.5f, 2.45f, 10.7f), new Vector3(4.5f, F2 + 2.45f, 3.5f), new Vector3(2.7f, F2 + 2.45f, 9.5f),
                            new Vector3(6.5f, F2 + 2.45f, 9.5f) };
        foreach (Vector3 lp in lamps)
        {
            houseLights.Add(PointLight("Luz de la casa", lp, new Color(1f, 0.84f, 0.62f), 1.3f, 7.5f));
            NoCollider(Box("Lámpara", lp.x - 0.18f, lp.z - 0.18f, lp.x + 0.18f, lp.z + 0.18f, lp.y + 0.1f, 0.12f, lampGlow));
        }
        houseLights.Add(PointLight("Luz del porche", new Vector3(4.6f, 2.4f, -0.8f), new Color(1f, 0.8f, 0.55f), 1.2f, 7f));
        NoCollider(Box("Farolito del porche", 4.45f, -0.24f, 4.75f, -0.2f, 2.25f, 0.25f, lampGlow));
        {
            var moonGo = new GameObject("Luna");
            moonGo.transform.SetParent(level);
            moonGo.transform.rotation = Quaternion.Euler(38f, 150f, 0f);
            Light moon = moonGo.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(0.55f, 0.65f, 0.9f);
            moon.intensity = 0.18f;
            moon.shadows = LightShadows.Soft;
        }

        // ---------- Manchas ----------
        Transform st = Group("Manchas");
        float[,] floorG = { { 5.0f, 1.4f }, { 6.4f, 2.8f }, { 4.4f, 5.0f }, { 7.4f, 5.6f }, { 1.6f, 1.2f }, { 6.0f, 6.3f },     // living
                            { 11.0f, 1.6f }, { 13.8f, 4.7f }, { 14.8f, 1.2f }, { 10.4f, 4.8f },                                   // comedor
                            { 11.6f, 7.2f }, { 14.8f, 7.0f }, { 12.2f, 10.0f }, { 15.0f, 9.6f },                                  // cocina
                            { 2.8f, 8.0f }, { 3.0f, 11.5f }, { 2.3f, 9.6f },                                                       // recibidor
                            { 6.5f, 8.6f }, { 7.6f, 8.0f },                                                                         // baño
                            { 6.0f, 10.4f }, { 8.0f, 10.6f } };                                                                     // lavadero
        float[,] floorU = { { 2.0f, 2.8f }, { 6.6f, 2.6f }, { 3.0f, 5.6f }, { 7.2f, 5.8f }, { 5.2f, 6.3f },                      // dormitorio
                            { 2.6f, 8.0f }, { 3.0f, 10.5f }, { 2.4f, 11.6f },                                                       // pasillo de arriba
                            { 5.4f, 8.4f }, { 7.6f, 9.0f }, { 5.0f, 10.5f }, { 8.2f, 10.4f }, { 7.0f, 8.0f } };                   // estudio
        int si = 0;
        for (int i = 0; i < floorG.GetLength(0); i++) FloorStainY(st, floorG[i, 0], floorG[i, 1], 0f, si++, false);
        for (int i = 0; i < floorU.GetLength(0); i++) FloorStainY(st, floorU[i, 0], floorU[i, 1], F2, si++, false);
        MakeStain(st, new Vector3(0.09f, 1.4f, 1.6f), Quaternion.Euler(0f, -90f, 0f), 0.55f, false, true);          // living, pared oeste
        MakeStain(st, new Vector3(0.75f, 1.3f, 0.09f), Quaternion.Euler(0f, 180f, 0f), 0.55f, false, true);          // living, pared sur
        MakeStain(st, new Vector3(12.0f, 0.765f, 3.0f), Quaternion.Euler(90f, 20f, 0f), 0.35f, false, true);       // mesa del comedor
        MakeStain(st, new Vector3(15.91f, 1.2f, 5.0f), Quaternion.Euler(0f, 90f, 0f), 0.55f, false, true);          // comedor, pared este
        MakeStain(st, new Vector3(11.7f, 0.955f, 11.55f), Quaternion.Euler(90f, 30f, 0f), 0.4f, false, true);      // mesada
        MakeStain(st, new Vector3(15.91f, 1.3f, 8.6f), Quaternion.Euler(0f, 90f, 0f), 0.55f, false, true);          // cocina, pared este
        MakeStain(st, new Vector3(3.91f, 1.2f, 9.5f), Quaternion.Euler(0f, 90f, 0f), 0.5f, false, true);            // recibidor
        MakeStain(st, new Vector3(1.2f, F2 + 1.3f, 6.91f), Quaternion.Euler(0f, 0f, 0f), 0.55f, false, true);       // dormitorio
        MakeStain(st, new Vector3(6.0f, F2 + 0.765f, 10.75f), Quaternion.Euler(90f, 40f, 0f), 0.35f, false, true); // escritorio
        MakeStain(st, new Vector3(4.09f, F2 + 1.2f, 10.5f), Quaternion.Euler(0f, -90f, 0f), 0.55f, false, true);   // estudio, pared oeste
        // Sangre lavada (solo con UV): en este nivel cuenta para el 90 %
        FloorStainY(st, 6.0f, 8.2f, 0f, 60, true);
        FloorStainY(st, 8.0f, 8.9f, 0f, 61, true);
        FloorStainY(st, 5.2f, 11.0f, 0f, 62, true);
        FloorStainY(st, 2.4f, 2.0f, 0f, 63, true);
        FloorStainY(st, 5.6f, 9.6f, F2, 64, true);

        // ---------- Objetos fuera de lugar (9) ----------
        Transform ms = Group("Desorden");
        MakeMessyModel(ms, "La silla", "SillaComedor", mWood, new Vector3(11.3f, 0.22f, 4.6f), new Vector3(-90f, 30f, 0f), new Vector3(12.1f, 0f, 3.72f), 180f);
        MakeMessyModel(ms, "La silla", "SillaComedor", mWood, new Vector3(14.4f, 0.22f, 3.2f), new Vector3(-90f, -70f, 0f), new Vector3(12.9f, 0f, 3.72f), 180f);
        MakeMessyModel(ms, "El libro", "Libro", Mat("LibroRojo", new Color(0.55f, 0.15f, 0.12f)), new Vector3(5.2f, 0f, 4.2f), new Vector3(0f, 40f, 0f), new Vector3(1.85f, 0.45f, 3.4f), 15f);
        MakeMessyModel(ms, "La botella", "Botella", Mat("BotellaVerde", new Color(0.18f, 0.42f, 0.22f)), new Vector3(10.6f, 0.037f, 7.6f), new Vector3(0f, 0f, 90f), new Vector3(9.4f, 0.95f, 10.4f), 0f);
        MakeMessyModel(ms, "La olla", "Olla", mMetal, new Vector3(14.2f, 0.09f, 10.2f), new Vector3(0f, 0f, 75f), new Vector3(12.0f, 0.95f, 11.6f), 0f);
        MakeMessyModel(ms, "La silla", "Silla3", mWood, new Vector3(14.4f, 0.26f, 8.8f), new Vector3(-90f, 120f, 0f), new Vector3(13.0f, 0f, 9.1f), 180f);
        MakeMessyModel(ms, "La almohada", "Almohada", fabricMat(), new Vector3(2.4f, F2 + 0.1f, 3.4f), new Vector3(0f, 25f, 0f), new Vector3(4.5f, F2 + 0.6f, 0.45f), 0f);
        MakeMessyModel(ms, "La lámpara", "LamparaDePie", mMetal, new Vector3(1.6f, F2 + 0.23f, 4.6f), new Vector3(90f, 30f, 0f), new Vector3(1.0f, F2, 0.6f), 0f);
        MakeMessyModel(ms, "La silla", "Silla2", mWood, new Vector3(5.2f, F2 + 0.26f, 9.4f), new Vector3(-90f, 60f, 0f), new Vector3(8.0f, F2, 10.0f), -90f);

        // ---------- Pruebas (12) ----------
        Transform ev = Group("Pruebas");
        Color brass2 = new Color(0.78f, 0.6f, 0.25f);
        MakeEvidence(ev, "Casquillo", new Vector3(4.6f, 0.02f, 3.0f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, 40, 90), brass2);
        MakeEvidence(ev, "Casquillo", new Vector3(14.2f, 0.02f, 2.2f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, -20, 90), brass2);
        MakeEvidence(ev, "Casquillo", new Vector3(7.8f, F2 + 0.02f, 8.6f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, 70, 90), brass2);
        MakeEvidence(ev, "Casquillo", new Vector3(3.2f, F2 + 0.02f, 9.0f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.045f, 0.06f), Quaternion.Euler(0, 10, 90), brass2);
        MakeEvidence(ev, "Celular del chofer", new Vector3(6.8f, 0.015f, 4.0f), PrimitiveType.Cube, new Vector3(0.08f, 0.012f, 0.16f), Quaternion.Euler(0, 30, 0), new Color(0.1f, 0.1f, 0.12f));
        MakeEvidence(ev, "Llaves del auto", new Vector3(10.6f, 0.015f, 0.8f), PrimitiveType.Cube, new Vector3(0.1f, 0.012f, 0.04f), Quaternion.Euler(0, 20, 0), new Color(0.72f, 0.74f, 0.76f));
        MakeEvidence(ev, "Botella rota", new Vector3(13.6f, 0.03f, 4.9f), PrimitiveType.Cylinder, new Vector3(0.08f, 0.1f, 0.08f), Quaternion.Euler(0, 0, 90), new Color(0.2f, 0.4f, 0.25f));
        MakeEvidence(ev, "Cuchillo de cocina", new Vector3(13.6f, 0.015f, 9.8f), PrimitiveType.Cube, new Vector3(0.03f, 0.01f, 0.28f), Quaternion.Euler(0, 60, 0), new Color(0.75f, 0.76f, 0.78f));
        MakeEvidence(ev, "Guante de cuero", new Vector3(6.6f, 0.02f, 10.0f), PrimitiveType.Cube, new Vector3(0.22f, 0.04f, 0.12f), Quaternion.Euler(0, -25, 0), new Color(0.16f, 0.11f, 0.08f));
        MakeEvidence(ev, "Encendedor de oro", new Vector3(7.0f, F2 + 0.775f, 10.6f), PrimitiveType.Cube, new Vector3(0.04f, 0.06f, 0.015f), Quaternion.Euler(0, 15, 0), brass2);
        MakeEvidence(ev, "Billetera del comisario", new Vector3(2.6f, F2 + 0.015f, 4.2f), PrimitiveType.Cube, new Vector3(0.2f, 0.03f, 0.12f), Quaternion.identity, new Color(0.3f, 0.2f, 0.12f));
        MakeEvidence(ev, "Reloj de bolsillo", new Vector3(5.9f, F2 + 0.62f, 0.36f), PrimitiveType.Cylinder, new Vector3(0.06f, 0.01f, 0.06f), Quaternion.identity, brass2);

        // ---------- Cuerpos (3) ----------
        Transform bd = Group("Cuerpos");
        MakeBody(bd, "El guardaespaldas", new Vector3(5.6f, 0f, 2.0f), 25f);                                  // living
        MakeBodyPosed(bd, "El chofer", new Vector3(15.55f, 0f, 7.6f), -90f, "pared", 0.0f);                   // cocina, contra la pared
        MakeBodyPosed(bd, "El comisario Ferrán", new Vector3(6.5f, F2, 10.09f), 0f, "escritorio", 0.05f);     // arriba, en su escritorio

        // ---------- Jugador, linterna de mano y reglas ----------
        MakePlayer(new Vector3(4.6f, 0.2f, -1.6f), 0f);
        GameObject playerGo = GameObject.Find("Jugador (Tomás)");
        Light headlamp = null;
        if (playerGo)
        {
            Transform camT = playerGo.transform.Find("Cámara");
            if (camT)
            {
                var hl = new GameObject("Linterna de mano");
                hl.transform.SetParent(camT, false);
                hl.transform.localPosition = new Vector3(0.18f, -0.12f, 0.1f);
                headlamp = hl.AddComponent<Light>();
                headlamp.type = LightType.Spot;
                headlamp.spotAngle = 58f;
                headlamp.range = 11f;
                headlamp.intensity = 2.2f;
                headlamp.color = new Color(1f, 0.93f, 0.8f);
                headlamp.shadows = LightShadows.Soft;
            }
        }
        var apGo = new GameObject("Apagón");
        apGo.transform.SetParent(level);
        Apagon ap = apGo.AddComponent<Apagon>();
        ap.lights = houseLights.ToArray();
        ap.headlamp = headlamp;
        ap.glowMats = new[] { lampGlow };
        var hu = new GameObject("Huellas de barro");
        hu.transform.SetParent(level);
        hu.AddComponent<Huellas>();

        GameManager gm = MakeGameManager(null, null);
        gm.requiredClean = 0.9f;
        Transform rooms = Group("Cuartos");
        MakeRoomY(rooms, "Living", "el", 0f, 0f, 9f, 7f, -1f, 2.6f);
        MakeRoomY(rooms, "Comedor", "el", 9f, 0f, 16f, 6f, -1f, 2.6f);
        MakeRoomY(rooms, "Cocina", "la", 9f, 6f, 16f, 12f, -1f, 2.6f);
        MakeRoomY(rooms, "Recibidor", "el", 0f, 7f, 4f, 12f, -1f, 2.6f);
        MakeRoomY(rooms, "Baño", "el", 4f, 7f, 9f, 9.4f, -1f, 2.6f);
        MakeRoomY(rooms, "Lavadero", "el", 4f, 9.4f, 9f, 12f, -1f, 2.6f);
        MakeRoomY(rooms, "Dormitorio", "el", 0f, 0f, 9f, 7f, 2.6f, 6f);
        MakeRoomY(rooms, "Pasillo de arriba", "el", 0f, 7f, 4f, 12f, 2.6f, 6f);
        MakeRoomY(rooms, "Estudio", "el", 4f, 7f, 9f, 12f, 2.6f, 6f);
        gm.levelNumber = 3;
        gm.levelTitle = "La casa del lago";
        gm.startMinutes = 120; // 2:00
        gm.totalTime = 660f;   // 11 minutos
        gm.basePay = 1300;
        gm.nextScene = "";
        gm.hiddenCounts = true;
        gm.bodiesDrip = true;
        gm.wrapMaterial = Mat("SabanaEnvolver", new Color(0.86f, 0.86f, 0.83f));
        gm.deliverHint = "Llévalo a la camioneta, en el muelle";
        gm.vanPlace = "la camioneta del muelle";
        gm.allCleanHint = "Todo limpio: vuelve a la camioneta del muelle";
        gm.exitGoal = "Vuelve a la camioneta del muelle antes de que llegue la policía";
        gm.arrestPlace = "Casa del lago, camino viejo km 9";
        gm.recommendations = new[]
        {
            "S:2|Linterna UV: alguien lavó sangre y en este trabajo cuenta para el 90 %. Sin ella es casi imposible.",
            "S:6|Bolsas para cadáveres: los cuerpos gotean. Sin bolsas hay que envolverlos con R (6 s cada uno).",
            "S:7|Cubrebotas: el camino al muelle es de barro. Sin ellos, párate en el felpudo al entrar.",
            "S:4|Carro de transporte: la camioneta está a 20 metros y uno de los cuerpos está arriba.",
            "K:4|Espalda fuerte: caminas más rápido con un cuerpo al hombro.",
            "K:9|Sangre fría: 30 segundos más desde el principio.",
            "K:0|Muñeca firme: son más de 40 manchas.",
        };
        gm.callText =
            "—Señor Arce. Camino del lago, kilómetro 9: la casa de campo del comisario Ferrán. Tres personas no van a volver a la ciudad; " +
            "una está arriba, en el estudio. Mi camioneta lo espera en el muelle.\n\n" +
            "No hay luz (el tablero está en el lavadero). Los cuerpos gotean: envuélvalos. Afuera hay barro: use el felpudo. " +
            "Y alguien lavó sangre que no se ve. La policía pasa a las 2:11.";
        gm.introLines = new[]
        {
            "Señor Arce. Esta vez el trabajo es fuera de la ciudad.",
            "Camino del lago, kilómetro 9. La casa de campo del comisario Ferrán. Sí, ese Ferrán.",
            "Tres personas no van a volver a la ciudad. Una está arriba, en el estudio. Mi camioneta lo espera en el muelle, al final del camino.",
            "A la casa le cortaron la luz. El tablero está en el lavadero, abajo. Usted decide si pierde tiempo en eso.",
            "Los cuerpos sangran. Si los carga así, va a dejar un camino de gotas. Envuélvalos en una sábana con la [R], o compre bolsas en la tablet.",
            "Afuera hay barro. Límpiese los zapatos en el felpudo del porche, o va a llenar la casa de huellas.",
            "Alguien intentó limpiar antes que usted, y lo hizo mal. Hay sangre que no se ve: sin una linterna ultravioleta no va a llegar al noventa por ciento.",
            "Mi consejo: antes de empezar abra la tablet [Tab]. Linterna, bolsas, cubrebotas. Y si tiene puntos, gástelos: este trabajo es largo.",
            "La policía pasa a las 2:11. Once minutos.",
            "Ah, y el comisario tenía una caja fuerte. Él decía que el reloj siempre marca la misma hora. Tic, tac.",
        };
        gm.winStory =
            "La camioneta arranca por el camino de tierra. En el asiento, el sobre de siempre, pero esta vez sin nota: solo el reloj dibujado, con las agujas en las 3:06.\n\n" +
            "En la radio dicen que el comisario Ferrán «se tomó unos días» y que el archivo de la comisaría quedará cerrado por refacciones.";
        gm.docFoundLine = "Tomás vuelve a leer la última línea de la carpeta roja. Su nombre. Su hora. El próximo archivo es el de la comisaría.";
        gm.docMissedLine = "El comisario guardaba algo en esa casa. Tomás piensa en la caja fuerte del estudio y en la hora que se repite en todos los papeles.";

        Save(scene, Scene3);
    }

    static Material fabricMat() { return Mat("TelaLago", new Color(0.48f, 0.42f, 0.54f)); }

    // ---------- Menú principal: calle nocturna frente al edificio ----------

    static void BuildMenu()
    {
        var scene = Begin("Calle (fondo del menú)");
        RenderSettings.fogStartDistance = 12f;
        RenderSettings.fogEndDistance = 45f;

        Material asphalt = TexMat("AsfaltoCalle", Concrete("AsfaltoCalle", new Color(0.13f, 0.14f, 0.16f), 44, 0.25f), 0.35f);
        Material sidewalk = TexMat("Vereda", Tiles("Baldosa", new Color(0.36f, 0.37f, 0.39f), new Color(0.22f, 0.23f, 0.24f), 3, 14), 0.2f);
        Material brick = TexMat("Ladrillo", Bricks("Ladrillo", new Color(0.42f, 0.22f, 0.17f), new Color(0.30f, 0.29f, 0.28f)), 0.05f);
        Material winWarm = Mat("VentanaCalida", new Color(1f, 0.78f, 0.45f));
        Material winBlue = Mat("VentanaAzul", new Color(0.55f, 0.7f, 1f));
        Material winDark = Mat("VentanaApagada", new Color(0.05f, 0.06f, 0.08f));
        Material van = Mat("Camioneta", new Color(0.82f, 0.83f, 0.80f));
        Material vanStripe = Mat("FranjaCamioneta", new Color(0.62f, 0.17f, 0.145f));
        Material glass = Mat("Vidrio", new Color(0.06f, 0.08f, 0.11f));
        Material tire = Mat("Neumatico", new Color(0.05f, 0.05f, 0.05f));
        Material headlight = Mat("Faro", new Color(1f, 0.95f, 0.8f));
        foreach (Material m in new[] { winWarm, winBlue, headlight })
            if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", m.color * 1.5f); }

        // Calle, vereda y edificio
        Box("Calle", -20, -14, 34, 4, -0.1f, 0.1f, asphalt);
        Box("Vereda", -20, 4, 34, 7, -0.1f, 0.25f, sidewalk);
        Box("Cordón", -20, 3.9f, 34, 4.0f, -0.1f, 0.27f, Mat("Cordon", new Color(0.5f, 0.5f, 0.5f)));
        Box("Edificio", -20, 7, 34, 9, 0, 14f, brick);
        Material stucco = TexMat("Revoque", Concrete("Revoque", new Color(0.34f, 0.31f, 0.28f), 30, 0.12f), 0.1f);
        NoCollider(Box("Planta baja (revoque)", -20, 6.985f, 34, 7.0f, 0.15f, 3.1f, stucco));
        Transform fach = Group("Fachada");
        const float zW = 6.985f;          // frente de la pared
        bool fachadaModelos = HasModel("VentanaEdificio");

        if (fachadaModelos)
        {
            // Cornisa arriba y moldura entre la planta baja y el primer piso
            for (float cx = -17f; cx < 34f; cx += 6f)
            {
                Model("Cornisa", new Vector3(cx, 13.33f, zW), 180f, mWhite, fach);
                Model("Moldura", new Vector3(cx, 3.1f, zW), 180f, mWhite, fach);
            }
            // Planta baja: entrada del edificio, el bar (debajo del neón) y locales con persiana
            Model("PuertaEdificio", new Vector3(6.8f, 0.15f, zW), 180f, mDoor, fach);
            Model("VidrieraBar", new Vector3(10.8f, 0.15f, zW), 180f, mDarkWood, fach);
            foreach (float px in new[] { -14.5f, -9.0f, -4.6f, 1.6f, 15.4f, 19.6f, 24.2f, 29.0f })
                Model("PersianaLocal", new Vector3(px, 0.15f, zW), 180f, mMetal, fach);
            Model("Contenedor", new Vector3(14.3f, 0.15f, 6.2f), 180f, mGreen, fach);
            // Pisos de arriba: ventanas (algunas con cortina), balcones, aires y la escalera de incendio
            System.Random rng = new System.Random(5);
            int col = 0;
            for (float wx = -16f; wx < 32f; wx += 3f, col++)
                for (int row = 0; row < 3; row++)
                {
                    float cx = wx + 0.7f, by = 3.5f + row * 3.4f;
                    double r = rng.NextDouble();
                    Material wm = r < 0.28 ? winWarm : r < 0.40 ? winBlue : winDark;
                    bool curtain = wm != winDark && rng.NextDouble() < 0.6;
                    GameObject w = Model(curtain ? "VentanaEdificioCortina" : "VentanaEdificio", new Vector3(cx, by, zW), 180f, wm, fach);
                    SwapMaterial(w, "Ed_Vidrio", wm);
                    if (row > 0 && (col % 4 == 1) && !(cx > 15.5f && cx < 20f)) Model("Balcon", new Vector3(cx, by - 0.02f, zW), 180f, mMetal, fach);
                    else if (rng.NextDouble() < 0.22 && !(cx > 15.5f && cx < 20f)) Model("AireAcondicionado", new Vector3(cx + 0.45f, by - 0.6f, zW), 180f, mWhite, fach);
                }
            Model("EscaleraIncendio", new Vector3(17.7f, 0.3f, zW), 180f, mMetal, fach);
            // caño de bajada
            NoCollider(Part(fach, PrimitiveType.Cylinder, new Vector3(-0.95f, 7.0f, 6.9f), new Vector3(0.1f, 7.0f, 0.1f), mMetal, "Caño de bajada"));
            NoCollider(Part(fach, PrimitiveType.Cylinder, new Vector3(22.55f, 7.0f, 6.9f), new Vector3(0.1f, 7.0f, 0.1f), mMetal, "Caño de bajada"));
        }
        else
        {
            Box("Puerta del edificio", 6f, 6.94f, 7.6f, 7.0f, 0.25f, 2.4f, mDoor);
            System.Random rng = new System.Random(5);
            for (float wx = -16f; wx < 32f; wx += 3f)
                for (int row = 0; row < 3; row++)
                {
                    if (row == 0 && wx > 4.5f && wx < 8f) continue;
                    double r = rng.NextDouble();
                    Material wm = r < 0.25 ? winWarm : r < 0.38 ? winBlue : winDark;
                    NoCollider(Box("Ventana", wx, 6.94f, wx + 1.4f, 7.0f, 3.2f + row * 3.4f, 1.8f, wm));
                }
        }

        // Camioneta de Limpiezas Arce y un auto estacionado
        if (HasModel("CamionetaArce"))
        {
            GameObject vanGo = Model("CamionetaArce", new Vector3(0.0f, 0f, 1.0f), 90f, van, level);
            GlowModelMats(vanGo, 1.6f, "Cam_Faro", "Cam_Luz_Trasera");
            if (HasModel("AutoSedan"))
            {
                GameObject car = Model("AutoSedan", new Vector3(15.6f, 0f, 1.15f), -90f, van, level);
                car.transform.rotation = Quaternion.Euler(0f, -84f, 0f);
            }
        }
        else
        {
            Box("Caja de la camioneta", 0f, 0f, 4.8f, 2.0f, 0.45f, 1.9f, van);
            Box("Cabina", 4.8f, 0.1f, 5.9f, 1.9f, 0.45f, 1.3f, van);
            NoCollider(Box("Parabrisas", 5.88f, 0.25f, 5.94f, 1.75f, 1.15f, 0.5f, glass));
            NoCollider(Box("Franja roja", 0f, -0.02f, 4.8f, 0.0f, 1.0f, 0.3f, vanStripe));
            foreach (Vector3 p in new[] { new Vector3(1.0f, 0.4f, -0.02f), new Vector3(4.9f, 0.4f, -0.02f), new Vector3(1.0f, 0.4f, 2.02f), new Vector3(4.9f, 0.4f, 2.02f) })
            {
                GameObject w = Deco(PrimitiveType.Cylinder, p, new Vector3(0.8f, 0.12f, 0.8f), tire);
                w.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            }
            Transform logo = Anchor(level, "Logo Limpiezas Arce", 2.4f, 1.72f, 0.059f, 'S');
            Lamina(logo, 3.9f, 0.53f, 0f, DecoMat("logo_arce", new Color(0.62f, 0.17f, 0.145f)));
        }

        // Farol de la calle
        Light lamp;
        if (HasModel("Farol"))
        {
            GameObject f = Model("Farol", new Vector3(-6.0f, 0.15f, 4.8f), 180f, mMetal, level);
            GlowModelMats(f, 2.2f, "Ed_FarolLuz", "Ed_FarolVidrio");
            lamp = PointLight("Luz del farol", new Vector3(-6.0f, 4.3f, 3.75f), new Color(1f, 0.78f, 0.5f), 2.6f, 15f);
        }
        else
        {
            Box("Poste del farol", -2.08f, 4.72f, -1.92f, 4.88f, 0.25f, 4.6f, mMetal);
            Box("Brazo del farol", -2.0f, 4.0f, -1.9f, 4.88f, 4.75f, 0.1f, mMetal);
            lamp = PointLight("Luz del farol", new Vector3(-1.95f, 4.5f, 4.1f), new Color(1f, 0.78f, 0.5f), 2.4f, 14f);
        }
        foreach (Transform t in fach.GetComponentsInChildren<Transform>(true))
            if (t.parent == fach) GlowModelMats(t.gameObject, 1.4f, "Ed_VidrioLocal", "Ed_FarolLuz");
        PointLight("Luz de las ventanas", new Vector3(10f, 4f, 5.5f), new Color(0.6f, 0.7f, 1f), 0.8f, 12f);
        PointLight("Luz del bar", new Vector3(10.8f, 1.3f, 5.6f), new Color(1f, 0.55f, 0.4f), 1.1f, 6f);
        PointLight("Luz de la entrada", new Vector3(7.9f, 2.5f, 6.4f), new Color(1f, 0.8f, 0.55f), 0.9f, 5f);
        PointLight("Faros encendidos", new Vector3(fachadaModelos ? 3.65f : 6.6f, 0.8f, 1f), new Color(1f, 0.95f, 0.8f), 1.0f, 5f);

        // Cartel de neón del bar y charcos
        Transform neonSign = Anchor(level, "Neón BAR EL FARO", 10.8f, fachadaModelos ? 2.66f : 2.4f, 7.0f, 'S', 0.1f);
        Part(neonSign, PrimitiveType.Cube, new Vector3(0f, 0f, -0.04f), new Vector3(2.5f, 0.86f, 0.06f), Mat("NeonCaja", new Color(0.05f, 0.05f, 0.07f)), "Caja");
        Lamina(neonSign, 2.4f, 0.8f, 0f, DecoMat("neon_bar", new Color(1f, 0.35f, 0.65f), 1.6f));
        PointLight("Luz del neón", new Vector3(10.8f, 2.5f, 6.2f), new Color(1f, 0.4f, 0.75f), 1.4f, 7f);
        Material puddle = Mat("Charco", new Color(0.03f, 0.035f, 0.05f));
        if (puddle.HasProperty("_Smoothness")) puddle.SetFloat("_Smoothness", 0.96f);
        if (puddle.HasProperty("_Glossiness")) puddle.SetFloat("_Glossiness", 0.96f);
        foreach (Vector4 p in new[] { new Vector4(-1.2f, 2.7f, 2.4f, 1.1f), new Vector4(3.2f, -1.8f, 1.6f, 0.9f), new Vector4(8.6f, 2.9f, 2.8f, 1.2f), new Vector4(12.5f, -0.6f, 1.4f, 0.8f), new Vector4(16.5f, 2.4f, 2.0f, 0.9f) })
        {
            GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            NoCollider(c);
            c.name = "Charco";
            c.transform.SetParent(level);
            c.transform.position = new Vector3(p.x, 0.003f, p.y);
            c.transform.localScale = new Vector3(p.z, 0.002f, p.w);
            c.GetComponent<Renderer>().sharedMaterial = puddle;
        }
        // Luz de los relámpagos (apagada hasta que cae uno)
        GameObject skyGo = new GameObject("Relámpago");
        skyGo.transform.SetParent(level);
        skyGo.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
        Light sky = skyGo.AddComponent<Light>();
        sky.type = LightType.Directional;
        sky.color = new Color(0.72f, 0.8f, 1f);
        sky.intensity = 0f;

        // Cámara del menú
        GameObject camGo = new GameObject("Cámara del menú");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(level);
        camGo.transform.position = new Vector3(-5.5f, 1.5f, -6.5f);
        camGo.transform.rotation = Quaternion.Euler(-2f, 40f, 0f);
        Camera cam = camGo.AddComponent<Camera>();
        EnablePostOnCamera(camGo);
        cam.fieldOfView = 55f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.055f, 0.08f);
        camGo.AddComponent<AudioListener>();

        var menu = new GameObject("MenuPrincipal").AddComponent<MainMenu>();
        menu.cam = camGo.transform;
        menu.flickerLight = lamp;
        menu.skyLight = sky;
        menu.titleFont = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fuentes/DejaVuSerif-Bold.ttf");
        menu.uiFont = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fuentes/DejaVuSansCondensed-Bold.ttf");
        menu.bodyFont = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fuentes/DejaVuSans.ttf");
        menu.levelThumbs = new Texture2D[4];
        for (int i = 0; i < 4; i++) menu.levelThumbs[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(DecorDir + "menu_nivel" + (i + 1) + ".png");

        Save(scene, SceneMenu);
    }

    // ---------- Partes comunes ----------

    static UnityEngine.SceneManagement.Scene Begin(string rootName)
    {
        EnsureFolders();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        level = new GameObject(rootName).transform;

        mWall = TexMat("Pared", Wallpaper("PapelTapiz", new Color(0.56f, 0.60f, 0.53f), new Color(0.50f, 0.54f, 0.47f)), 0.05f);
        mCeiling = TexMat("Techo", Concrete("Yeso", new Color(0.62f, 0.62f, 0.60f), 40, 0.06f), 0.02f);
        mWood = Mat("Madera", new Color(0.42f, 0.29f, 0.20f));
        mDarkWood = Mat("MaderaOscura", new Color(0.24f, 0.17f, 0.12f));
        mCounter = Mat("Mesada", new Color(0.78f, 0.80f, 0.82f));
        mWhite = Mat("Blanco", new Color(0.85f, 0.85f, 0.82f));
        mMetal = Mat("Metal", new Color(0.6f, 0.63f, 0.66f));
        mZocalo = Mat("Zocalo", new Color(0.86f, 0.84f, 0.78f));
        mMoldura = Mat("Moldura", new Color(0.9f, 0.89f, 0.85f));
        mDoor = Mat("Puerta", new Color(0.29f, 0.20f, 0.15f));
        mGreen = Mat("Salida", new Color(0.3f, 1f, 0.6f));
        if (mGreen.HasProperty("_EmissionColor")) { mGreen.EnableKeyword("_EMISSION"); mGreen.SetColor("_EmissionColor", new Color(0.2f, 0.9f, 0.5f)); }
        mStain = StainMat("Mancha", Color.white);
        mStainUV = StainMat("ManchaUV", new Color(0.8f, 0.6f, 1f));

        // Ambiente nocturno
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.17f, 0.20f, 0.27f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.04f, 0.055f, 0.08f);
        RenderSettings.fogStartDistance = 7f;
        RenderSettings.fogEndDistance = 20f;

        var moonGo = new GameObject("Luna");
        moonGo.transform.SetParent(level);
        moonGo.transform.rotation = Quaternion.Euler(50f, 30f, 0f);
        Light moon = moonGo.AddComponent<Light>();
        moon.type = LightType.Directional;
        moon.color = new Color(0.5f, 0.61f, 0.8f);
        moon.intensity = 0.25f;

        return scene;
    }

    // ---------- Postproceso (URP): brillo, contraste, color, resplandor y viñeta ----------
    // Se arma por reflexión: si el proyecto no usa URP, simplemente no se agrega nada.
    static System.Type FindType(string full)
    {
        foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            System.Type t = asm.GetType(full);
            if (t != null) return t;
        }
        return null;
    }

    static void SetMember(object obj, string name, object value)
    {
        var p = obj.GetType().GetProperty(name);
        if (p != null && p.CanWrite) { p.SetValue(obj, value, null); return; }
        var f = obj.GetType().GetField(name);
        if (f != null) f.SetValue(obj, value);
    }

    // Activa el parámetro de un efecto: efecto.campo.Override(valor)
    static void Param(object comp, string field, object value)
    {
        var f = comp.GetType().GetField(field);
        if (f == null) return;
        object p = f.GetValue(comp);
        var m = p.GetType().GetMethod("Override");
        if (m == null) return;
        var pt = m.GetParameters()[0].ParameterType;
        if (pt.IsEnum && value is string) value = System.Enum.Parse(pt, (string)value);
        else if (pt == typeof(float)) value = System.Convert.ToSingle(value);
        m.Invoke(p, new[] { value });
    }

    // Cámara con postproceso y antialiasing (SMAA)
    static void EnablePostOnCamera(GameObject camGo)
    {
        System.Type t = FindType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData");
        if (t == null) return;
        Component data = camGo.GetComponent(t);
        if (data == null) data = camGo.AddComponent(t);
        SetMember(data, "renderPostProcessing", true);
        var aa = t.GetProperty("antialiasing");
        if (aa != null) aa.SetValue(data, System.Enum.Parse(aa.PropertyType, "SubpixelMorphologicalAntiAliasing"), null);
    }

    static void SetupPostProcess(string sceneName, float exposure, float contrast, float saturation, float temperature, float bloom, float vignette)
    {
        System.Type volT = FindType("UnityEngine.Rendering.Volume");
        System.Type profT = FindType("UnityEngine.Rendering.VolumeProfile");
        if (volT == null || profT == null) return;
        var go = new GameObject("Postproceso (brillo y contraste)");
        Component vol = go.AddComponent(volT);
        SetMember(vol, "isGlobal", true);
        string path = Gen + "/Post_" + sceneName + ".asset";
        AssetDatabase.DeleteAsset(path);
        var prof = ScriptableObject.CreateInstance(profT);
        AssetDatabase.CreateAsset(prof, path);
        var add = profT.GetMethod("Add", new[] { typeof(System.Type), typeof(bool) });
        System.Func<string, object> Effect = (n) =>
        {
            System.Type et = FindType("UnityEngine.Rendering.Universal." + n);
            if (et == null) return null;
            var c = add.Invoke(prof, new object[] { et, true }) as ScriptableObject;
            if (c != null) { c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(c, prof); }
            return c;
        };
        object tm = Effect("Tonemapping");
        if (tm != null) Param(tm, "mode", "ACES");
        object ca = Effect("ColorAdjustments");
        if (ca != null)
        {
            Param(ca, "postExposure", exposure);
            Param(ca, "contrast", contrast);
            Param(ca, "saturation", saturation);
        }
        object wb = Effect("WhiteBalance");
        if (wb != null) Param(wb, "temperature", temperature);
        object bl = Effect("Bloom");
        if (bl != null) { Param(bl, "threshold", 1.0f); Param(bl, "intensity", bloom); Param(bl, "scatter", 0.65f); }
        object vg = Effect("Vignette");
        if (vg != null) { Param(vg, "intensity", vignette); Param(vg, "smoothness", 0.45f); }
        object fg = Effect("FilmGrain");
        if (fg != null) { Param(fg, "type", "Thin1"); Param(fg, "intensity", 0.22f); }
        SetMember(vol, "sharedProfile", prof);
        EditorUtility.SetDirty(prof);
    }

    static void Save(UnityEngine.SceneManagement.Scene scene, string path)
    {
        // Aspecto de cada escena: exposición, contraste, saturación, temperatura, resplandor, viñeta
        if (path == Scene1) SetupPostProcess("Nivel1", 0.35f, 22f, -14f, -6f, 0.55f, 0.32f);
        else if (path == Scene2) SetupPostProcess("Nivel2", 0.25f, 24f, -26f, -4f, 0.6f, 0.34f);
        else if (path == Scene3) SetupPostProcess("Nivel3", 0.3f, 22f, -18f, -12f, 0.6f, 0.36f);
        else SetupPostProcess("Menu", 0.2f, 18f, -10f, -10f, 0.8f, 0.38f);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);

        var list = new List<EditorBuildSettingsScene>();
        foreach (string p in new[] { SceneMenu, Scene1, Scene2, Scene3 })
            if (p == path || System.IO.File.Exists(p)) list.Add(new EditorBuildSettingsScene(p, true));
        EditorBuildSettings.scenes = list.ToArray();
        AssetDatabase.SaveAssets();
    }

    static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets", "TurnoDeNoche");
        if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Root, "Generado");
    }

    static Shader LitShader()
    {
        Shader s = null;
        if (GraphicsSettings.currentRenderPipeline != null) s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        return s;
    }

    // Crea el material o reutiliza el existente (así las escenas ya construidas no pierden referencias).
    static Material Mat(string name, Color color)
    {
        string path = Gen + "/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(LitShader()) { name = name };
            AssetDatabase.CreateAsset(m, path);
        }
        else m.shader = LitShader();

        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.15f);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.15f);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material StainMat(string name, Color tint)
    {
        string path = Gen + "/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Sprites/Default")) { name = name };
            AssetDatabase.CreateAsset(m, path);
        }
        m.mainTexture = StainTexture();
        m.color = tint;
        EditorUtility.SetDirty(m);
        return m;
    }

    static Transform Group(string name)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(level);
        return t;
    }

    // Cambia en un modelo el material de la lista (ej. el vidrio de una ventana) por otro
    static void SwapMaterial(GameObject go, string manifestName, Material to)
    {
        string target = "Modelo_" + System.Text.RegularExpressions.Regex.Replace(manifestName, "[^A-Za-z0-9_-]", "_");
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
        {
            Material[] ms = r.sharedMaterials;
            bool changed = false;
            for (int k = 0; k < ms.Length; k++)
                if (ms[k] != null && (ms[k].name == target || ms[k].name == manifestName)) { ms[k] = to; changed = true; }
            if (changed) r.sharedMaterials = ms;
        }
    }

    // Hace que brillen (emisión) los materiales de un modelo: faros, vidrieras encendidas, faroles
    static void GlowModelMats(GameObject go, float k, params string[] names)
    {
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            foreach (Material m in r.sharedMaterials)
            {
                if (m == null || !m.HasProperty("_EmissionColor")) continue;
                foreach (string n in names)
                    if (m.name == "Modelo_" + n || m.name == n)
                    {
                        m.EnableKeyword("_EMISSION");
                        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                        m.SetColor("_EmissionColor", m.color * k);
                        EditorUtility.SetDirty(m);
                    }
            }
    }

    // Mueble angosto al lado de la cocina, con los mismos colores del modelo CocinaCompleta
    static void RellenoMesada(float x1, float x2)
    {
        LoadModelMats();
        ModelMat mm;
        Material front = modelMats.TryGetValue("Color_M08", out mm) ? ModelMaterial(mm) : mDarkWood;
        Material top = modelMats.TryGetValue("Color_M03", out mm) ? ModelMaterial(mm) : mMetal;
        Box("Relleno mesada", x1, 0.1f, x2, 0.72f, 0f, 0.92f, front);
        Box("Relleno mesada (tapa)", x1, 0.1f, x2, 0.72f, 0.92f, 0.03f, top);
        GameObject handle = Box("Relleno mesada (manija)", (x1 + x2) / 2f - 0.01f, 0.71f, (x1 + x2) / 2f + 0.01f, 0.73f, 0.55f, 0.25f, mMetal);
        NoCollider(handle);
    }

    static void NoCollider(GameObject go)
    {
        Collider c = go.GetComponent<Collider>();
        if (c) Object.DestroyImmediate(c);
    }

    // Caja alineada a los ejes entre (x1,z1) y (x2,z2), desde la altura y0 con alto h.
    static GameObject Box(string name, float x1, float z1, float x2, float z2, float y0, float h, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(level);
        float w = Mathf.Abs(x2 - x1), d = Mathf.Abs(z2 - z1);
        go.transform.position = new Vector3(Mathf.Min(x1, x2) + w / 2f, y0 + h / 2f, Mathf.Min(z1, z2) + d / 2f);
        go.transform.localScale = new Vector3(w, h, d);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        WorldUV(go);
        return go;
    }

    static GameObject Deco(PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.transform.SetParent(level);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        NoCollider(go);
        return go;
    }

    static void Wall(float x1, float z1, float x2, float z2)
    {
        if (Mathf.Approximately(x1, x2)) Box("Pared", x1 - WallT, z1, x1 + WallT, z2, 0, WallH, mWall);
        else Box("Pared", x1, z1 - WallT, x2, z1 + WallT, 0, WallH, mWall);
        Trim(x1, z1, x2, z2);
    }

    // Puerta de salida en una pared este (x fija), entre z1 y z2.
    static void ExitDoorAt(float x, float z1, float z2)
    {
        GameObject door = Box("Puerta de salida", x - 0.05f, z1, x + 0.05f, z2, 0, 2.15f, mDoor);
        door.AddComponent<ExitDoor>();
        Box("Dintel", x - 0.08f, z1, x + 0.08f, z2, 2.15f, WallH - 2.15f, mWall);
        float zc = (z1 + z2) / 2f;
        NoCollider(Box("Cartel SALIDA", x - 0.12f, zc - 0.3f, x - 0.08f, zc + 0.3f, 2.26f, 0.26f, mGreen));
        Transform sign = Anchor(level, "Cartel SALIDA (luz)", x, 2.39f, zc, 'W', 0.041f);
        Lamina(sign, 0.6f, 0.26f, 0f, DecoMat("cartel_salida", new Color(0.1f, 0.55f, 0.28f), 0.9f));
    }

    static void Table(float cx, float cz, Material top, Material cloth)
    {
        Box("Mesa", cx - 0.5f, cz - 0.5f, cx + 0.5f, cz + 0.5f, 0.72f, 0.05f, top);
        NoCollider(Box("Mantel", cx - 0.42f, cz - 0.42f, cx + 0.42f, cz + 0.42f, 0.77f, 0.005f, cloth));
        Box("Pata", cx - 0.06f, cz - 0.06f, cx + 0.06f, cz + 0.06f, 0, 0.72f, mDarkWood);
        Box("Silla", cx - 0.2f, cz - 1.05f, cx + 0.2f, cz - 0.65f, 0, 0.45f, mWood);
        Box("Silla", cx - 0.2f, cz + 0.65f, cx + 0.2f, cz + 1.05f, 0, 0.45f, mWood);
    }

    static Light PointLight(string name, Vector3 pos, Color color, float intensity, float range)
    {
        var go = new GameObject(name);
        go.transform.SetParent(level);
        go.transform.position = pos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        return l;
    }

    // Herramienta en primera persona: sin sombras ni colisiones
    static void ViewOnly(GameObject go)
    {
        foreach (Collider c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
        {
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }
    }

    static GameObject ViewPart(PrimitiveType type, Transform parent, Vector3 pos, Quaternion rot, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        NoCollider(go);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = rot;
        go.transform.localScale = scale;
        var rend = go.GetComponent<Renderer>();
        rend.sharedMaterial = mat;
        rend.shadowCastingMode = ShadowCastingMode.Off;
        return go;
    }

    static void FloorStain(Transform parent, Vector2 p, int i, bool hidden)
    {
        float size = 0.55f + ((i * 37) % 50) / 100f;
        MakeStain(parent, new Vector3(p.x, hidden ? 0.014f : 0.012f, p.y), Quaternion.Euler(90f, i * 75f, 0f), size, hidden);
    }

    static void MakeStain(Transform parent, Vector3 pos, Quaternion rot, float size, bool hidden, bool sponge = false)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = hidden ? "Mancha oculta (UV)" : "Mancha";
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.rotation = rot;
        go.transform.localScale = new Vector3(size * 1.6f, size * 1.6f, 1f);
        var rend = go.GetComponent<Renderer>();
        rend.sharedMaterial = hidden ? mStainUV : mStain;
        rend.shadowCastingMode = ShadowCastingMode.Off;
        NoCollider(go);
        var col = go.AddComponent<BoxCollider>();
        col.size = new Vector3(0.8f, 0.8f, 0.05f);
        col.isTrigger = true;
        var s = go.AddComponent<Stain>();
        s.size = size;
        s.hidden = hidden;
        s.needsSponge = sponge;
        if (sponge) go.name = "Mancha (esponja)";
    }

    // Objeto fuera de lugar: se crea en su posición desordenada y guarda la correcta.
    static GameObject MakeMessy(Transform parent, string name, PrimitiveType type, Vector3 scale, Material mat,
                                Vector3 messyPos, Vector3 messyEuler, Vector3 targetPos, Vector3 targetEuler)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = "Fuera de lugar: " + name;
        go.transform.SetParent(parent);
        go.transform.position = messyPos;
        go.transform.rotation = Quaternion.Euler(messyEuler);
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        var m = go.AddComponent<Messy>();
        m.displayName = name;
        m.targetPos = targetPos;
        m.targetEuler = targetEuler;
        return go;
    }

    // Mesa (tapa + pata) como un solo objeto que se puede volcar y acomodar.
    static GameObject MakeMessyTable(Transform parent, string name, Material top, Vector3 messyPos, Vector3 messyEuler, Vector3 targetPos, Vector3 targetEuler)
    {
        var root = new GameObject("Fuera de lugar: " + name);
        root.transform.SetParent(parent);
        root.transform.position = messyPos;
        root.transform.rotation = Quaternion.Euler(messyEuler);
        Part(root.transform, PrimitiveType.Cube, new Vector3(0f, 0.745f, 0f), new Vector3(1f, 0.05f, 1f), top, "Tapa");
        Part(root.transform, PrimitiveType.Cube, new Vector3(0f, 0.36f, 0f), new Vector3(0.12f, 0.72f, 0.12f), mDarkWood, "Pata");
        var col = root.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 0.4f, 0f);
        col.size = new Vector3(1f, 0.8f, 1f);
        var m = root.AddComponent<Messy>();
        m.displayName = name;
        m.targetPos = targetPos;
        m.targetEuler = targetEuler;
        return root;
    }

    // Balde con agua: enjuaga el trapeador o la esponja; se ensucia después de 4 usos.
    static void MakeBucket(Vector3 pos)
    {
        var root = new GameObject("Balde con agua");
        root.transform.SetParent(level);
        root.transform.position = pos;
        if (HasModel("BaldeTrapeador"))
        {
            // Balde amarillo con ruedas, escurridor y asa (cada uno girado distinto)
            root.transform.rotation = Quaternion.Euler(0f, Mathf.Repeat(pos.x * 53f + pos.z * 29f, 360f), 0f);
            GameObject m = SpawnModel("BaldeTrapeador", Mat("Balde", new Color(0.95f, 0.72f, 0.08f)), false, true);
            m.transform.SetParent(root.transform, false);
            var wm = root.AddComponent<Water>();
            wm.uses = 4;
            foreach (Renderer r in m.GetComponentsInChildren<Renderer>())
                if (r.name == "Agua") wm.waterRenderer = r;
            return;
        }
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        body.name = "Balde";
        body.transform.SetParent(root.transform, false);
        body.transform.localPosition = new Vector3(0f, 0.2f, 0f);
        body.transform.localScale = new Vector3(0.36f, 0.2f, 0.36f);
        body.GetComponent<Renderer>().sharedMaterial = Mat("Balde", new Color(0.25f, 0.42f, 0.62f));
        GameObject water = Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.37f, 0f), new Vector3(0.32f, 0.01f, 0.32f), Mat("Agua", new Color(0.35f, 0.62f, 0.82f)), "Agua");
        var w = root.AddComponent<Water>();
        w.uses = 4;
        w.waterRenderer = water.GetComponent<Renderer>();
    }

    // Fregadero sobre la mesada: agua limpia sin límite. pos = centro, a la altura de la mesada.
    static void MakeSink(Vector3 pos, float yaw = 0f)
    {
        var root = new GameObject("Fregadero");
        root.transform.SetParent(level);
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        GameObject water = null;
        if (HasModel("FregaderoCocina"))
        {
            // Pileta doble de acero con canilla, apoyada sobre la mesada (la canilla queda contra la pared)
            GameObject m = SpawnModel("FregaderoCocina", mMetal, false, false);
            m.transform.SetParent(root.transform, false);
            foreach (Renderer r in m.GetComponentsInChildren<Renderer>())
                if (r.name == "Agua") water = r.gameObject;
        }
        else
        {
            Part(root.transform, PrimitiveType.Cube, new Vector3(0f, 0.01f, 0f), new Vector3(0.6f, 0.04f, 0.42f), mMetal, "Pileta");
            water = Part(root.transform, PrimitiveType.Cube, new Vector3(0f, 0.035f, 0f), new Vector3(0.5f, 0.005f, 0.32f), Mat("Agua", new Color(0.35f, 0.62f, 0.82f)), "Agua");
            Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.15f, -0.18f), new Vector3(0.04f, 0.15f, 0.04f), mMetal, "Canilla");
        }
        var col = root.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 0.12f, 0f);
        col.size = new Vector3(0.8f, 0.3f, 0.5f);
        col.isTrigger = true;
        var w = root.AddComponent<Water>();
        w.infinite = true;
        if (water) w.waterRenderer = water.GetComponent<Renderer>();
    }

    // Modelo 3D de cada prueba (si su FBX está en Modelos/; si no, se usa una figura simple).
    static readonly Dictionary<string, string> EvidenceModel = new Dictionary<string, string>
    {
        { "Casquillo", "Casquillo" }, { "Teléfono roto", "TelefonoRoto" }, { "Billetera del contador", "Billetera" },
        { "Billetera del comprador", "Billetera" }, { "Vaso con huellas", "Vaso" }, { "Guante de cuero", "Guante" },
        { "Llaves del auto", "Llaves" }, { "Agenda del contador", "Agenda" }, { "Cuchillo de cocina", "Cuchillo" },
        { "Encendedor de oro", "Encendedor" }, { "Botella rota", "BotellaRota" }, { "Celular del comprador", "Celular" },
        { "Sombrero de fieltro", "Sombrero" }, { "Reloj de bolsillo", "RelojDeBolsillo" }, { "Servilleta con labial", "Servilleta" },
        { "Billetera del comisario", "Billetera" }, { "Celular del chofer", "Celular" }, { "Agenda del comisario", "Agenda" },
    };

    static bool HasModel(string model)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(ModelDir + model + ".fbx") != null;
    }

    // Mitad de la altura de una figura simple con su escala y rotación (para apoyar el modelo en la superficie).
    static float HalfHeight(PrimitiveType type, Vector3 scale, Quaternion rot)
    {
        Vector3 h = type == PrimitiveType.Cylinder ? new Vector3(scale.x * 0.5f, scale.y, scale.z * 0.5f)
                  : type == PrimitiveType.Quad ? new Vector3(scale.x * 0.5f, scale.y * 0.5f, 0f)
                  : scale * 0.5f;
        return Mathf.Abs((rot * Vector3.right).y) * h.x + Mathf.Abs((rot * Vector3.up).y) * h.y + Mathf.Abs((rot * Vector3.forward).y) * h.z;
    }

    static void MakeEvidence(Transform parent, string name, Vector3 pos, PrimitiveType type, Vector3 scale, Quaternion rot, Color color)
    {
        var root = new GameObject("Prueba: " + name);
        root.transform.SetParent(parent);
        root.transform.position = pos;
        var col = root.AddComponent<BoxCollider>();
        col.size = new Vector3(0.35f, 0.25f, 0.35f);
        col.isTrigger = true;

        string model;
        if (EvidenceModel.TryGetValue(name, out model) && HasModel(model))
        {
            float surface = pos.y - HalfHeight(type, scale, rot);
            GameObject go = SpawnModel(model, null, false, false);
            go.name = "Modelo";
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = new Vector3(0f, surface - pos.y, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, rot.eulerAngles.y + ModelYawOffset, 0f);
        }
        else
        {
            GameObject prim = GameObject.CreatePrimitive(type);
            NoCollider(prim);
            prim.name = "Modelo";
            prim.transform.SetParent(root.transform, false);
            prim.transform.localRotation = rot;
            prim.transform.localScale = scale;
            prim.GetComponent<Renderer>().sharedMaterial = Mat("Prueba_" + name.Replace(" ", ""), color);
        }

        root.AddComponent<Evidence>().displayName = name;
    }

    // Documento secreto. Si title/body/note son null, quedan los textos por defecto (nivel 1).
    static void MakeDoc(string objName, Vector3 pos, Quaternion rot, Vector3 scale, PrimitiveType type, Color color,
                        string title, string body, string note, string model = null)
    {
        if (model != null && HasModel(model))
        {
            float surface = pos.y - HalfHeight(type, scale, rot);
            var root = new GameObject(objName);
            root.transform.SetParent(level);
            root.transform.position = new Vector3(pos.x, surface, pos.z);
            root.transform.rotation = Quaternion.Euler(0f, rot.eulerAngles.y + ModelYawOffset, 0f);
            GameObject go = SpawnModel(model, null, false, false);
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            var c2 = root.AddComponent<BoxCollider>();
            c2.center = new Vector3(0f, 0.05f, 0f);
            c2.size = new Vector3(0.35f, 0.12f, 0.4f);
            c2.isTrigger = true;
            var ld2 = root.AddComponent<LoreDocument>();
            if (title != null) ld2.title = title;
            if (body != null) ld2.body = body;
            if (note != null) ld2.note = note;
            return;
        }

        GameObject doc = GameObject.CreatePrimitive(type);
        doc.name = objName;
        doc.transform.SetParent(level);
        doc.transform.position = pos;
        doc.transform.rotation = rot;
        doc.transform.localScale = scale;
        doc.GetComponent<Renderer>().sharedMaterial = Mat("Doc_" + objName.Replace(" ", "").Replace(":", ""), color);
        NoCollider(doc);
        var col = doc.AddComponent<BoxCollider>();
        col.size = type == PrimitiveType.Quad ? new Vector3(1f, 1f, 0.2f) : new Vector3(2.5f, 4f, 3f);
        col.isTrigger = true;

        var ld = doc.AddComponent<LoreDocument>();
        if (title != null) ld.title = title;
        if (body != null) ld.body = body;
        if (note != null) ld.note = note;
    }

    // Cuerpo cubierto con una sábana (sin detalles explícitos): solo asoman los zapatos.
    // Colores de ropa para que los cadáveres no sean iguales (multiplican la textura gris)
    static int bodyVariant;
    static readonly Color[] BodyTops = { Color.white, new Color(0.45f, 0.55f, 0.95f), new Color(1f, 0.55f, 0.5f) };
    static readonly Color[] BodyPants = { Color.white, new Color(0.75f, 0.6f, 0.45f), new Color(0.45f, 0.45f, 0.55f) };

    // Cadáver en una pose: "escritorio" (desplomado sobre la mesa), "silla" (echado hacia atrás)
    // o "pared" (sentado en el piso contra la pared). pos = centro de la cadera a nivel del piso.
    static void MakeBodyPosed(Transform parent, string name, Vector3 pos, float yaw, string pose, float seatLift)
    {
        string model = "Cadaver" + char.ToUpper(pose[0]) + pose.Substring(1);
        MakeBody(parent, name, pos, yaw);
        if (!HasModel(model) || !HasModel("Cadaver")) return;
        Transform root = parent.Find("Cuerpo: " + name);
        Body body = root.GetComponent<Body>();
        // El modelo acostado que ya se creó pasa a ser el de arrastre
        Transform lying = root.GetChild(0);
        lying.gameObject.SetActive(false);
        GameObject m = SpawnModel(model, Mat("Sabana", Color.white), false, false);
        m.name = "Pose: " + pose;
        m.transform.SetParent(root, false);
        m.transform.localPosition = new Vector3(0f, seatLift, 0f);
        m.transform.localRotation = Quaternion.identity;
        // Misma ropa que el modelo acostado
        Renderer[] src = lying.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in m.GetComponentsInChildren<Renderer>())
            foreach (Renderer s2 in src)
                if (s2.name == r.name) r.sharedMaterial = s2.sharedMaterial;
        body.poseVisual = m;
        body.dragVisual = lying.gameObject;
        var col = root.GetComponent<BoxCollider>();
        if (pose == "pared") { col.center = new Vector3(0f, 0.45f, 0.15f); col.size = new Vector3(0.85f, 0.9f, 1.1f); }
        else { col.center = new Vector3(0f, 0.6f, 0.05f); col.size = new Vector3(0.7f, 1.2f, 0.95f); }
    }

    static void MakeBody(Transform parent, string name, Vector3 pos, float yaw)
    {
        var root = new GameObject("Cuerpo: " + name);
        root.transform.SetParent(parent);
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        var col = root.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 0.25f, 0f);
        col.size = new Vector3(0.8f, 0.5f, 2.0f);
        col.isTrigger = true;

        Material sheet = Mat("Sabana", new Color(0.78f, 0.80f, 0.82f));
        Material shoes = Mat("Zapatos", new Color(0.08f, 0.07f, 0.06f));
        if (HasModel("Cadaver"))
        {
            // Persona tirada boca arriba (modelo de Mixamo): cabeza hacia +z. Cada cuerpo con ropa de otro color.
            GameObject m = SpawnModel("Cadaver", sheet, false, false);
            m.transform.SetParent(root.transform, false);
            m.transform.localPosition = new Vector3(0f, 0.004f, 0f);
            m.transform.localRotation = Quaternion.identity;
            int v = bodyVariant++ % BodyTops.Length;
            if (v > 0)
                foreach (Renderer r in m.GetComponentsInChildren<Renderer>())
                {
                    if (r.name == "Remera") r.sharedMaterial = TintedCopy(r.sharedMaterial, "CadaverRemera" + v, BodyTops[v]);
                    if (r.name == "Pantalon") r.sharedMaterial = TintedCopy(r.sharedMaterial, "CadaverPantalon" + v, BodyPants[v]);
                }
            col.center = new Vector3(0f, 0.16f, 0f);
            col.size = new Vector3(0.9f, 0.34f, 1.8f);
            if (HasModel("CadaverHombro"))
            {
                // Pose para llevarlo al hombro (origen en la cadera), con la misma ropa
                GameObject c = SpawnModel("CadaverHombro", sheet, false, false);
                c.name = "Al hombro";
                c.transform.SetParent(root.transform, false);
                c.transform.localPosition = Vector3.zero;
                c.transform.localRotation = Quaternion.identity;
                Renderer[] src = m.GetComponentsInChildren<Renderer>(true);
                foreach (Renderer r in c.GetComponentsInChildren<Renderer>())
                {
                    foreach (Renderer s2 in src) if (s2.name == r.name) r.sharedMaterial = s2.sharedMaterial;
                    r.shadowCastingMode = ShadowCastingMode.Off;   // que no tape la luz de la linterna
                }
                c.SetActive(false);
                root.AddComponent<Body>().carryVisual = c;
            }
        }
        else if (HasModel("CuerpoSabana"))
        {
            // Cuerpo boca arriba bajo una sábana: cabeza hacia +z, los zapatos asoman en -z
            GameObject m = SpawnModel("CuerpoSabana", sheet, false, false);
            m.transform.SetParent(root.transform, false);
            m.transform.localPosition = new Vector3(0f, 0.002f, 0f);
            m.transform.localRotation = Quaternion.identity;
            col.center = new Vector3(0f, 0.18f, 0.05f);
            col.size = new Vector3(1.0f, 0.36f, 2.05f);
        }
        else
        {
            Part(root.transform, PrimitiveType.Cube, new Vector3(0f, 0.11f, -0.1f), new Vector3(0.62f, 0.22f, 1.6f), sheet, "Sábana");
            Part(root.transform, PrimitiveType.Sphere, new Vector3(0f, 0.17f, 0.78f), new Vector3(0.34f, 0.26f, 0.34f), sheet, "Cabeza bajo la sábana");
            Part(root.transform, PrimitiveType.Cube, new Vector3(-0.12f, 0.08f, -0.98f), new Vector3(0.11f, 0.14f, 0.22f), shoes, "Zapato");
            Part(root.transform, PrimitiveType.Cube, new Vector3(0.12f, 0.08f, -0.98f), new Vector3(0.11f, 0.14f, 0.22f), shoes, "Zapato");
        }

        Body bodyComp = root.GetComponent<Body>();
        if (bodyComp == null) bodyComp = root.AddComponent<Body>();
        bodyComp.displayName = "el cuerpo";
    }

    static GameObject Part(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat, string name)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        NoCollider(go);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    // ---------- Texturas generadas para paredes y pisos (cada textura = 1 x 1 metro) ----------

    static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 982451653;
            h = (h ^ (h >> 13)) * 1274126177;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777215f;
        }
    }

    // Ruido suave (interpolado), en celdas de "cell" píxeles, que se repite cada "size" píxeles.
    static float SmoothNoise(int x, int y, int cell, int size, int seed)
    {
        int n = size / cell;
        float fx = (float)x / cell, fy = (float)y / cell;
        int x0 = Mathf.FloorToInt(fx), y0 = Mathf.FloorToInt(fy);
        float tx = fx - x0, ty = fy - y0;
        tx = tx * tx * (3f - 2f * tx); ty = ty * ty * (3f - 2f * ty);
        float a = Hash(x0 % n, y0 % n, seed), b = Hash((x0 + 1) % n, y0 % n, seed);
        float c = Hash(x0 % n, (y0 + 1) % n, seed), d = Hash((x0 + 1) % n, (y0 + 1) % n, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
    }

    static Color Shade(Color c, float f) { return new Color(c.r * f, c.g * f, c.b * f, 1f); }

    static Texture2D SaveTex(string name, int size, Color[] px)
    {
        string path = Gen + "/Tex_" + name + ".asset";
        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        bool isNew = t == null || t.width != size;
        if (isNew)
        {
            if (t != null) AssetDatabase.DeleteAsset(path);
            t = new Texture2D(size, size, TextureFormat.RGBA32, true) { name = "Tex_" + name };
        }
        t.wrapMode = TextureWrapMode.Repeat;
        t.filterMode = FilterMode.Trilinear;
        t.anisoLevel = 4;
        t.SetPixels(px);
        t.Apply(true);
        if (isNew) AssetDatabase.CreateAsset(t, path);
        else EditorUtility.SetDirty(t);
        return t;
    }

    // Papel tapiz a rayas verticales con un poco de textura.
    static Texture2D Wallpaper(string name, Color c1, Color c2)
    {
        const int N = 256; var px = new Color[N * N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            Color c = ((x / 16) % 2 == 0) ? c1 : c2;
            if (x % 32 == 0 || x % 32 == 31) c = Shade(c, 0.9f);
            float n = 0.94f + 0.08f * SmoothNoise(x, y, 8, N, 3) + 0.04f * (Hash(x, y, 9) - 0.5f);
            px[y * N + x] = Shade(c, n);
        }
        return SaveTex(name, N, px);
    }

    // Piso de tablas de madera: 5 tablas por metro, juntas alternadas y vetas.
    static Texture2D Planks(string name, Color baseC, int seed)
    {
        const int N = 256; var px = new Color[N * N];
        int plankW = N / 5;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            int row = y / plankW;
            int offset = (int)(Hash(row, 0, seed) * N);
            int seg = ((x + offset) % N) / (N / 2);
            float tint = 0.82f + 0.3f * Hash(row, seg, seed + 1);
            float grain = 0.9f + 0.1f * Mathf.Sin((y + SmoothNoise(x, y, 16, N, seed + 2) * 20f) * 0.9f);
            float n = 0.95f + 0.1f * SmoothNoise(x, y, 4, N, seed + 3);
            Color c = Shade(baseC, tint * grain * n);
            if (y % plankW < 2 || ((x + offset) % (N / 2)) < 2) c = Shade(baseC, 0.45f);   // juntas
            px[y * N + x] = c;
        }
        return SaveTex(name, N, px);
    }

    // Azulejos cuadrados con pastina.
    static Texture2D Tiles(string name, Color tileC, Color grout, int perMeter, int seed)
    {
        const int N = 256; var px = new Color[N * N];
        int cell = N / perMeter;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            bool g = (x % cell) < 3 || (y % cell) < 3;
            float v = 0.94f + 0.08f * Hash(x / cell, y / cell, seed) + 0.03f * (Hash(x, y, seed + 1) - 0.5f);
            px[y * N + x] = g ? Shade(grout, 0.95f + 0.05f * Hash(x, y, seed + 2)) : Shade(tileC, v);
        }
        return SaveTex(name, N, px);
    }

    // Piso a cuadros (damero) de cocina.
    static Texture2D Checker(string name, Color c1, Color c2, int perMeter)
    {
        const int N = 256; var px = new Color[N * N];
        int cell = N / perMeter;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            Color c = ((x / cell + y / cell) % 2 == 0) ? c1 : c2;
            if ((x % cell) < 2 || (y % cell) < 2) c = Shade(c, 0.75f);
            px[y * N + x] = Shade(c, 0.95f + 0.07f * SmoothNoise(x, y, 8, N, 5));
        }
        return SaveTex(name, N, px);
    }

    // Cemento / revoque: manchas suaves y puntitos.
    static Texture2D Concrete(string name, Color baseC, int seed, float contrast)
    {
        const int N = 256; var px = new Color[N * N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            float n = 0.5f * SmoothNoise(x, y, 64, N, seed) + 0.3f * SmoothNoise(x, y, 16, N, seed + 1) + 0.2f * Hash(x, y, seed + 2);
            px[y * N + x] = Shade(baseC, 1f - contrast + 2f * contrast * n);
        }
        return SaveTex(name, N, px);
    }

    // Ladrillos con junta.
    static Texture2D Bricks(string name, Color brick, Color mortar)
    {
        const int N = 256; var px = new Color[N * N];
        const int bh = 16, bw = 64;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            int row = y / bh;
            int xo = (x + ((row % 2) * bw / 2)) % N;
            bool m = (y % bh) < 2 || (xo % bw) < 2;
            float v = 0.85f + 0.3f * Hash(xo / bw, row, 21) + 0.06f * (Hash(x, y, 22) - 0.5f);
            px[y * N + x] = m ? mortar : Shade(brick, v);
        }
        return SaveTex(name, N, px);
    }

    static Material TexMat(string name, Texture2D tex, float smooth)
    {
        Material m = Mat(name, Color.white);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        EditorUtility.SetDirty(m);
        return m;
    }

    // UV en metros según la posición en el mundo: la textura no se estira en paredes largas.
    static void WorldUV(GameObject go)
    {
        MeshFilter mf = go.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;
        Mesh m = Object.Instantiate(mf.sharedMesh);
        m.name = go.name + " (UV)";
        Vector3[] v = m.vertices;
        Vector3[] n = m.normals;
        Vector2[] uv = new Vector2[v.Length];
        Transform t = go.transform;
        for (int i = 0; i < v.Length; i++)
        {
            Vector3 w = t.TransformPoint(v[i]);
            Vector3 wn = t.TransformDirection(n[i]);
            if (Mathf.Abs(wn.y) > 0.5f) uv[i] = new Vector2(w.x, w.z);
            else if (Mathf.Abs(wn.x) > 0.5f) uv[i] = new Vector2(w.z, w.y);
            else uv[i] = new Vector2(w.x, w.y);
        }
        m.uv = uv;
        mf.sharedMesh = m;
    }

    // ---------- Decoración de paredes ----------
    // Todo lo que cuelga de las paredes: cuadros, ventanas con cortinas, relojes, repisas, carteles...
    // (x, z) es un punto sobre el EJE de la pared; 'face' es hacia dónde mira el objeto (N=+z, S=-z, E=+x, W=-x).
    const string DecorDir = Root + "/Decor/";
    static Material mZocalo, mMoldura;

    static Vector3 FaceDir(char f)
    {
        return f == 'N' ? Vector3.forward : f == 'S' ? Vector3.back : f == 'E' ? Vector3.right : Vector3.left;
    }

    static Transform Anchor(Transform parent, string name, float x, float y, float z, char face, float extra = 0f)
    {
        Vector3 n = FaceDir(face);
        Transform t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.position = new Vector3(x, y, z) + n * (WallT + extra);
        t.rotation = Quaternion.LookRotation(n);
        return t;
    }

    static Material DecoMat(string tex, Color fallback, float emission = 0f)
    {
        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(DecorDir + tex + ".png");
        Material m = t != null ? TexMat("Deco_" + tex, t, 0.12f) : Mat("Deco_" + tex, fallback);
        if (m.HasProperty("_EmissionColor"))
        {
            if (emission > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", (t != null ? Color.white : fallback) * emission);
                if (t != null && m.HasProperty("_EmissionMap")) m.SetTexture("_EmissionMap", t);
            }
            else m.DisableKeyword("_EMISSION");
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    // Lámina (quad) que mira hacia +Z local
    static GameObject Lamina(Transform parent, float w, float h, float z, Material mat, float y = 0f)
    {
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        NoCollider(q);
        q.name = "Lámina";
        q.transform.SetParent(parent, false);
        q.transform.localPosition = new Vector3(0f, y, z);
        q.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        q.transform.localScale = new Vector3(w, h, 1f);
        q.GetComponent<Renderer>().sharedMaterial = mat;
        return q;
    }

    static void Marco(Transform a, float w, float h, float f, float d, Material m)
    {
        Part(a, PrimitiveType.Cube, new Vector3(0f, h / 2f + f / 2f, d / 2f), new Vector3(w + 2f * f, f, d), m, "Marco");
        Part(a, PrimitiveType.Cube, new Vector3(0f, -h / 2f - f / 2f, d / 2f), new Vector3(w + 2f * f, f, d), m, "Marco");
        Part(a, PrimitiveType.Cube, new Vector3(-w / 2f - f / 2f, 0f, d / 2f), new Vector3(f, h, d), m, "Marco");
        Part(a, PrimitiveType.Cube, new Vector3(w / 2f + f / 2f, 0f, d / 2f), new Vector3(f, h, d), m, "Marco");
    }

    static void Cuadro(Transform dc, string tex, float x, float y, float z, char face, float w, float h, Material frame, float f = 0.05f)
    {
        Transform a = Anchor(dc, "Cuadro (" + tex + ")", x, y, z, face);
        Marco(a, w, h, f, 0.035f, frame);
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0f, 0.005f), new Vector3(w, h, 0.01f), mDarkWood, "Fondo");
        Lamina(a, w, h, 0.0115f, DecoMat(tex, new Color(0.5f, 0.45f, 0.4f)));
    }

    static void Cartel(Transform dc, string tex, float x, float y, float z, char face, float w, float h, float emission = 0f)
    {
        Transform a = Anchor(dc, "Cartel (" + tex + ")", x, y, z, face);
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0f, 0.003f), new Vector3(w + 0.01f, h + 0.01f, 0.006f), mWhite, "Base");
        Lamina(a, w, h, 0.0065f, DecoMat(tex, Color.white, emission));
    }

    static void MarcoAt(Transform a, Vector3 c, float w, float h, float f, float d, Material m)
    {
        Part(a, PrimitiveType.Cube, c + new Vector3(0f, h / 2f + f / 2f, 0f), new Vector3(w + 2f * f, f, d), m, "Marco");
        Part(a, PrimitiveType.Cube, c + new Vector3(0f, -h / 2f - f / 2f, 0f), new Vector3(w + 2f * f, f, d), m, "Marco");
        Part(a, PrimitiveType.Cube, c + new Vector3(-w / 2f - f / 2f, 0f, 0f), new Vector3(f, h, d), m, "Marco");
        Part(a, PrimitiveType.Cube, c + new Vector3(w / 2f + f / 2f, 0f, 0f), new Vector3(f, h, d), m, "Marco");
    }

    // Ventana de guillotina: contramarco, marco con fondo, dos hojas con travesaños, cierre de bronce,
    // alféizar con faldón, barral con terminales y cortinas con pliegues (modelo Cortina).
    // Sin cortina (baño) lleva vidrio esmerilado.
    static void Ventana(Transform dc, float x, float y, float z, char face, float w, float h, Material curtain)
    {
        Transform a = Anchor(dc, "Ventana", x, y, z, face);
        Material frame = Mat("MarcoVentana", new Color(0.88f, 0.88f, 0.84f));
        Material sashM = Mat("HojaVentana", new Color(0.94f, 0.94f, 0.91f));
        Material brass = Mat("HerrajeVentana", new Color(0.75f, 0.6f, 0.3f));
        bool frosted = curtain == null;
        Lamina(a, w, h, 0.004f, frosted ? DecoMat("ventana_esmerilada", new Color(0.55f, 0.62f, 0.7f), 0.35f)
                                        : DecoMat("ventana_noche", new Color(0.08f, 0.1f, 0.2f), 0.55f));
        MarcoAt(a, new Vector3(0f, 0f, 0.01f), w + 0.1f, h + 0.1f, 0.075f, 0.02f, frame);      // contramarco
        MarcoAt(a, new Vector3(0f, 0f, 0.035f), w, h, 0.05f, 0.07f, frame);                    // marco con fondo
        // Hojas: la de arriba más atrás, la de abajo adelante (se ven las dos capas)
        float sh = h / 2f + 0.015f, f = 0.045f;
        for (int k = 0; k < 2; k++)
        {
            float cy = k == 0 ? h / 4f - 0.0075f : -h / 4f + 0.0075f;
            float cz = k == 0 ? 0.03f : 0.055f;
            Vector3 c = new Vector3(0f, cy, cz);
            MarcoAt(a, c, w - 2f * f, sh - 2f * f, f, 0.03f, sashM);
            Part(a, PrimitiveType.Cube, c, new Vector3(0.018f, sh - 2f * f, 0.018f), sashM, "Travesaño");
            if (w > 0.8f)
                Part(a, PrimitiveType.Cube, c, new Vector3(w - 2f * f, 0.018f, 0.018f), sashM, "Travesaño");
        }
        // Cierre en el encuentro de las hojas y tiradores abajo
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0.0f, 0.075f), new Vector3(0.07f, 0.018f, 0.02f), brass, "Cierre");
        Part(a, PrimitiveType.Cylinder, new Vector3(0.025f, 0.012f, 0.085f), new Vector3(0.018f, 0.008f, 0.018f), brass, "Perilla");
        foreach (float sx in new[] { -0.3f, 0.3f })
            Part(a, PrimitiveType.Cube, new Vector3(sx * w, -h / 2f + 0.03f, 0.08f), new Vector3(0.05f, 0.012f, 0.025f), brass, "Tirador");
        // Alféizar y faldón
        Part(a, PrimitiveType.Cube, new Vector3(0f, -h / 2f - 0.1f, 0.1f), new Vector3(w + 0.3f, 0.035f, 0.2f), frame, "Alféizar");
        Part(a, PrimitiveType.Cube, new Vector3(0f, -h / 2f - 0.15f, 0.015f), new Vector3(w + 0.16f, 0.07f, 0.03f), frame, "Faldón");
        if (frosted) return;

        // Barral con soportes y terminales
        float rodY = h / 2f + 0.36f, rodW = w + 1.0f;
        GameObject rod = Part(a, PrimitiveType.Cylinder, new Vector3(0f, rodY, 0.16f), new Vector3(0.025f, rodW / 2f, 0.025f), brass, "Barral");
        rod.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        foreach (float sx in new[] { -1f, 1f })
        {
            Part(a, PrimitiveType.Sphere, new Vector3(sx * (rodW / 2f + 0.03f), rodY, 0.16f), new Vector3(0.06f, 0.06f, 0.06f), brass, "Terminal");
            Part(a, PrimitiveType.Cube, new Vector3(sx * (rodW / 2f - 0.08f), rodY, 0.08f), new Vector3(0.02f, 0.03f, 0.16f), brass, "Soporte");
        }
        // Cortinas a los costados
        float pw = 0.42f + w * 0.12f, ph = h + 0.78f;
        for (int sgn = -1; sgn <= 1; sgn += 2)
        {
            Vector3 cpos = new Vector3(sgn * (w / 2f + 0.14f), rodY - 0.035f, 0.16f);
            if (HasModel("Cortina"))
            {
                GameObject c = SpawnModel("Cortina", curtain, false, false);
                c.name = "Cortina";
                c.transform.SetParent(a, false);
                c.transform.localPosition = cpos;
                c.transform.localRotation = Quaternion.identity;
                c.transform.localScale = new Vector3(pw / 0.6f, ph / 2.2f, 1f);
                foreach (Renderer r in c.GetComponentsInChildren<Renderer>())
                    if (r.name == "Tela") r.sharedMaterial = curtain;
            }
            else
            {
                for (int k = 0; k < 3; k++)
                    Part(a, PrimitiveType.Cube, new Vector3(sgn * (w / 2f + 0.06f + k * 0.12f), cpos.y - ph / 2f, 0.13f + (k % 2) * 0.035f),
                        new Vector3(0.15f, ph, 0.035f), curtain, "Cortina");
            }
        }
    }

    static void Reloj(Transform dc, float x, float y, float z, char face, float d = 0.36f)
    {
        Transform a = Anchor(dc, "Reloj de pared (3:06)", x, y, z, face);
        GameObject body = Part(a, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.025f), new Vector3(d, 0.025f, d), Mat("RelojAro", new Color(0.12f, 0.12f, 0.12f)), "Aro");
        body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Lamina(a, d * 0.7f, d * 0.7f, 0.0515f, DecoMat("reloj_pared", new Color(0.95f, 0.94f, 0.9f)));
    }

    static void Repisa(Transform dc, float x, float y, float z, char face, float w, int seed)
    {
        Transform a = Anchor(dc, "Repisa", x, y, z, face);
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0f, 0.11f), new Vector3(w, 0.03f, 0.22f), mWood, "Tabla");
        Part(a, PrimitiveType.Cube, new Vector3(-w / 2f + 0.1f, -0.08f, 0.08f), new Vector3(0.03f, 0.14f, 0.16f), mMetal, "Ménsula");
        Part(a, PrimitiveType.Cube, new Vector3(w / 2f - 0.1f, -0.08f, 0.08f), new Vector3(0.03f, 0.14f, 0.16f), mMetal, "Ménsula");
        Color[] cols = { new Color(0.55f, 0.15f, 0.12f), new Color(0.15f, 0.25f, 0.5f), new Color(0.2f, 0.4f, 0.25f), new Color(0.75f, 0.65f, 0.4f), new Color(0.3f, 0.2f, 0.15f) };
        var r = new System.Random(seed);
        float px = -w / 2f + 0.06f;
        int books = 4 + r.Next(4);
        for (int i = 0; i < books && px < w * 0.15f; i++)
        {
            float bw = 0.025f + (float)r.NextDouble() * 0.025f, bh = 0.17f + (float)r.NextDouble() * 0.07f;
            Part(a, PrimitiveType.Cube, new Vector3(px + bw / 2f, 0.015f + bh / 2f, 0.1f), new Vector3(bw, bh, 0.15f),
                Mat("LibroRepisa" + (i % cols.Length), cols[i % cols.Length]), "Libro");
            px += bw + 0.004f;
        }
        // Maceta con planta y un frasco
        Part(a, PrimitiveType.Cylinder, new Vector3(w / 2f - 0.16f, 0.075f, 0.11f), new Vector3(0.12f, 0.06f, 0.12f), Mat("Maceta", new Color(0.62f, 0.33f, 0.2f)), "Maceta");
        Part(a, PrimitiveType.Sphere, new Vector3(w / 2f - 0.16f, 0.19f, 0.11f), new Vector3(0.2f, 0.16f, 0.2f), Mat("Planta", new Color(0.2f, 0.42f, 0.2f)), "Planta");
        Part(a, PrimitiveType.Cylinder, new Vector3(w * 0.25f, 0.075f, 0.1f), new Vector3(0.08f, 0.06f, 0.08f), Mat("Frasco", new Color(0.7f, 0.8f, 0.78f)), "Frasco");
    }

    static void Extintor(Transform dc, float x, float z, char face)
    {
        Transform a = Anchor(dc, "Extintor", x, 0f, z, face);
        Material red = Mat("Extintor", new Color(0.75f, 0.08f, 0.06f));
        Material black = Mat("Negro", new Color(0.06f, 0.06f, 0.06f));
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.01f), new Vector3(0.06f, 0.1f, 0.02f), mMetal, "Soporte");
        Part(a, PrimitiveType.Cylinder, new Vector3(0f, 0.7f, 0.1f), new Vector3(0.15f, 0.22f, 0.15f), red, "Cilindro");
        Part(a, PrimitiveType.Cylinder, new Vector3(0f, 0.95f, 0.1f), new Vector3(0.05f, 0.03f, 0.05f), black, "Válvula");
        Part(a, PrimitiveType.Cube, new Vector3(0.02f, 1.0f, 0.1f), new Vector3(0.12f, 0.015f, 0.03f), black, "Manija");
        Part(a, PrimitiveType.Cube, new Vector3(-0.07f, 0.78f, 0.1f), new Vector3(0.02f, 0.32f, 0.02f), black, "Manguera");
    }

    static void TableroElectrico(Transform dc, float x, float y, float z, char face)
    {
        Transform a = Anchor(dc, "Tablero eléctrico", x, y, z, face);
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0f, 0.06f), new Vector3(0.42f, 0.56f, 0.12f), Mat("TableroGris", new Color(0.55f, 0.57f, 0.58f)), "Caja");
        Lamina(a, 0.2f, 0.25f, 0.121f, DecoMat("cartel_peligro", new Color(0.95f, 0.8f, 0.2f)), 0.08f);
        Part(a, PrimitiveType.Cylinder, new Vector3(0f, -0.4f, 0.03f), new Vector3(0.04f, 0.15f, 0.04f), mMetal, "Caño");
    }

    static void Toallero(Transform dc, float x, float y, float z, char face, float extra, Color towel)
    {
        Transform a = Anchor(dc, "Toallero", x, y, z, face, extra);
        GameObject bar = Part(a, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.06f), new Vector3(0.02f, 0.3f, 0.02f), mMetal, "Barra");
        bar.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Part(a, PrimitiveType.Cube, new Vector3(0f, -0.2f, 0.07f), new Vector3(0.45f, 0.42f, 0.03f), Mat("Toalla", towel), "Toalla");
    }

    static void Interruptor(Transform dc, float x, float y, float z, char face)
    {
        Transform a = Anchor(dc, "Interruptor", x, y, z, face);
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0f, 0.006f), new Vector3(0.08f, 0.12f, 0.012f), mWhite, "Tapa");
        Part(a, PrimitiveType.Cube, new Vector3(0f, 0.01f, 0.014f), new Vector3(0.02f, 0.035f, 0.01f), Mat("Tecla", new Color(0.8f, 0.8f, 0.78f)), "Tecla");
    }

    // Zócalo y moldura en las dos caras de cada pared (se llama desde Wall)
    static void Trim(float x1, float z1, float x2, float z2)
    {
        if (mZocalo == null) return;
        const float zh = 0.1f, zd = 0.02f, mh = 0.07f, md = 0.03f;
        if (Mathf.Approximately(x1, x2))
        {
            foreach (float s in new[] { -1f, 1f })
            {
                float f = x1 + s * WallT;
                NoCollider(Box("Zócalo", Mathf.Min(f, f + s * zd), z1, Mathf.Max(f, f + s * zd), z2, 0f, zh, mZocalo));
                NoCollider(Box("Moldura", Mathf.Min(f, f + s * md), z1, Mathf.Max(f, f + s * md), z2, WallH - mh, mh, mMoldura));
            }
        }
        else
        {
            foreach (float s in new[] { -1f, 1f })
            {
                float f = z1 + s * WallT;
                NoCollider(Box("Zócalo", x1, Mathf.Min(f, f + s * zd), x2, Mathf.Max(f, f + s * zd), 0f, zh, mZocalo));
                NoCollider(Box("Moldura", x1, Mathf.Min(f, f + s * md), x2, Mathf.Max(f, f + s * md), WallH - mh, mh, mMoldura));
            }
        }
    }

    // ---------- Puertas que se abren (E) ----------
    // vertical = pared con x fija (el hueco va a lo largo de z). wall = coordenada de la pared; a1..a2 = hueco.
    static void DoorAt(bool vertical, float wall, float a1, float a2, bool hingeAtEnd = false)
    {
        Material casing = Mat("Marco", new Color(0.86f, 0.84f, 0.78f));
        Material doorMat = Mat("PuertaMadera", new Color(0.52f, 0.35f, 0.22f));
        const float T = 0.08f, C = 0.025f, CW = 0.07f, HH = 2.15f;

        // Dintel (pared encima de la puerta) y marcos en las dos caras
        foreach (float s in new[] { -1f, 1f })
        {
            float f1 = wall + s * T, f2 = wall + s * (T + C);
            float lo = Mathf.Min(f1, f2), hi = Mathf.Max(f1, f2);
            if (vertical)
            {
                NoCollider(Box("Marco", lo, a1 - CW, hi, a1, 0, HH + CW, casing));
                NoCollider(Box("Marco", lo, a2, hi, a2 + CW, 0, HH + CW, casing));
                NoCollider(Box("Marco", lo, a1, hi, a2, HH, CW, casing));
            }
            else
            {
                NoCollider(Box("Marco", a1 - CW, lo, a1, hi, 0, HH + CW, casing));
                NoCollider(Box("Marco", a2, lo, a2 + CW, hi, 0, HH + CW, casing));
                NoCollider(Box("Marco", a1, lo, a2, hi, HH, CW, casing));
            }
        }
        if (vertical) Box("Dintel", wall - T, a1, wall + T, a2, HH, WallH - HH, mWall);
        else Box("Dintel", a1, wall - T, a2, wall + T, HH, WallH - HH, mWall);

        // Bisagra en a1 (o en a2 si hingeAtEnd); la hoja va hacia el otro lado del hueco
        var pivot = new GameObject("Puerta (bisagra)");
        pivot.transform.SetParent(level);
        float h = hingeAtEnd ? a2 - 0.01f : a1 + 0.01f;
        pivot.transform.position = vertical ? new Vector3(wall, 0.02f, h) : new Vector3(h, 0.02f, wall);
        pivot.transform.rotation = Quaternion.Euler(0f, (vertical ? -90f : 0f) + (hingeAtEnd ? 180f : 0f), 0f);
        float width = a2 - a1 - 0.02f;

        if (HasModel("Puerta"))
        {
            GameObject leaf = SpawnModel("Puerta", doorMat, false, true);
            Bounds b = ModelBounds(leaf);
            leaf.name = "Hoja";
            leaf.transform.SetParent(pivot.transform, false);
            // La hoja tiene que quedar hacia +X de la bisagra (si quedó al revés, se gira 180°)
            bool flip = b.center.x < 0f;
            float sx = width / Mathf.Max(0.01f, b.size.x);
            // La hoja llena el marco: del piso hasta 1 cm debajo del dintel (el modelo mide 2,05 m)
            float sy = (HH - 0.02f - 0.01f) / Mathf.Max(0.01f, b.size.y);
            leaf.transform.localRotation = flip ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
            leaf.transform.localScale = new Vector3(sx, sy, 1f);
            // Borde de la bisagra en x=0, base en el piso y centrada en el grosor de la pared
            leaf.transform.localPosition = flip
                ? new Vector3(b.max.x * sx, -b.min.y * sy, b.center.z)
                : new Vector3(-b.min.x * sx, -b.min.y * sy, -b.center.z);
        }
        else
        {
            GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.name = "Hoja";
            leaf.transform.SetParent(pivot.transform, false);
            leaf.transform.localPosition = new Vector3(width / 2f, (HH - 0.03f) / 2f, 0f);
            leaf.transform.localScale = new Vector3(width, HH - 0.03f, 0.04f);
            leaf.GetComponent<Renderer>().sharedMaterial = doorMat;
        }
        pivot.AddComponent<Door>();
    }

    static Bounds ModelBounds(GameObject go)
    {
        Bounds b = new Bounds(go.transform.position, Vector3.zero);
        bool first = true;
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
        {
            if (first) { b = r.bounds; first = false; }
            else b.Encapsulate(r.bounds);
        }
        return b;
    }

    // ---------- Colores y texturas de los modelos (Modelos/materiales.txt + Modelos/Texturas) ----------
    // Unity a veces no usa las texturas que vienen dentro del FBX; por eso el constructor crea
    // sus propios materiales con la textura de cada uno y los asigna por nombre de material.

    class ModelMat { public string name, model, tex, normal; public Color color; public float metal, rough; public bool cutout; }
    static Dictionary<string, ModelMat> modelMats;
    static Dictionary<string, ModelMat> modelMatsByModel;   // "Modelo|material": el mismo material puede estar en varios modelos
    static Dictionary<string, Material> builtMats;

    static void LoadModelMats()
    {
        if (modelMats != null) return;
        modelMats = new Dictionary<string, ModelMat>();
        modelMatsByModel = new Dictionary<string, ModelMat>();
        builtMats = new Dictionary<string, Material>();
        string path = ModelDir + "materiales.txt";
        if (!System.IO.File.Exists(path)) return;
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        foreach (string line in System.IO.File.ReadAllLines(path))
        {
            string[] p = line.Split('|');
            if (p.Length < 6) continue;
            string[] c = p[1].Split(',');
            var mm = new ModelMat
            {
                name = p[0],
                color = new Color(float.Parse(c[0], ci), float.Parse(c[1], ci), float.Parse(c[2], ci)),
                tex = p[2],
                metal = float.Parse(p[3], ci),
                rough = float.Parse(p[4], ci),
                model = p[5].Trim()
            };
            if (p.Length > 6)
                foreach (string flag in p[6].Split(';'))
                {
                    string fl = flag.Trim();
                    if (fl == "recorte") mm.cutout = true;
                    else if (fl.StartsWith("normal=")) mm.normal = fl.Substring(7);
                }
            modelMats[mm.name] = mm;
            modelMatsByModel[mm.model + "|" + mm.name] = mm;
        }
    }

    static Material ModelMaterial(ModelMat mm)
    {
        Material m;
        if (builtMats.TryGetValue(mm.name, out m)) return m;
        string safe = System.Text.RegularExpressions.Regex.Replace(mm.name, "[^A-Za-z0-9_-]", "_");
        m = Mat("Modelo_" + safe, mm.color);
        Texture2D tex = string.IsNullOrEmpty(mm.tex) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(ModelDir + "Texturas/" + mm.tex);
        if (tex != null)
        {
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
        }
        if (!string.IsNullOrEmpty(mm.normal)) SetNormalMap(m, ModelDir + "Texturas/" + mm.normal);
        if (mm.cutout) SetCutout(m);
        float metal = Mathf.Min(mm.metal, 0.3f);
        float smooth = Mathf.Clamp(1f - mm.rough, 0f, 0.5f);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        EditorUtility.SetDirty(m);
        builtMats[mm.name] = m;
        return m;
    }

    // Mapa de normales (relieve de la piel y la ropa): la textura se importa como Normal Map
    static void SetNormalMap(Material m, string path)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null && ti.textureType != TextureImporterType.NormalMap)
        {
            ti.textureType = TextureImporterType.NormalMap;
            ti.SaveAndReimport();
        }
        Texture2D nm = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (nm == null || !m.HasProperty("_BumpMap")) return;
        m.SetTexture("_BumpMap", nm);
        m.EnableKeyword("_NORMALMAP");
    }

    // Recorte por transparencia (pelo): se descartan los píxeles transparentes y se ven las dos caras
    static void SetCutout(Material m)
    {
        if (m.HasProperty("_AlphaClip")) m.SetFloat("_AlphaClip", 1f);
        if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", 0.45f);
        if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_ALPHATEST_ON");
        m.renderQueue = 2450;
    }

    // Copia de un material del modelo con otro color (ropa distinta para cada cadáver)
    static Material TintedCopy(Material src, string name, Color tint)
    {
        Material m = Mat(name, tint);
        foreach (string prop in new[] { "_BaseMap", "_MainTex", "_BumpMap" })
            if (src.HasProperty(prop) && m.HasProperty(prop)) m.SetTexture(prop, src.GetTexture(prop));
        if (src.IsKeywordEnabled("_NORMALMAP")) m.EnableKeyword("_NORMALMAP");
        if (src.HasProperty("_Smoothness") && m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", src.GetFloat("_Smoothness"));
        EditorUtility.SetDirty(m);
        return m;
    }

    static void ApplyModelMaterials(GameObject go, string model)
    {
        LoadModelMats();
        if (modelMats.Count == 0) return;
        ModelMat first = null;
        foreach (ModelMat mm in modelMatsByModel.Values) if (mm.model == model) { first = mm; break; }
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                string n = mats[i] != null ? mats[i].name.Replace(" (Instance)", "") : "";
                ModelMat mm;
                if (!modelMatsByModel.TryGetValue(model + "|" + n, out mm)) mm = first;
                if (mm != null) mats[i] = ModelMaterial(mm);
            }
            r.sharedMaterials = mats;
        }
    }

    // ---------- Modelos 3D (FBX en Assets/TurnoDeNoche/Modelos) ----------

    const string ModelDir = Root + "/Modelos/";
    // Si en Unity los muebles aparecen mirando hacia la pared, cambia este valor a 180 y vuelve a construir.
    const float ModelYawOffset = 0f;
    static int modelsFound, modelsMissing;
    static readonly HashSet<string> missingNames = new HashSet<string>();

    // Tamaño (ancho X, alto Y, fondo Z) de cada modelo: se usa para el cubo de respaldo si falta el FBX.
    static readonly Dictionary<string, Vector3> ModelSize = new Dictionary<string, Vector3>
    {
        { "Alfombra", new Vector3(1.92f, 0.01f, 2.56f) }, { "Almohada", new Vector3(0.6f, 0.21f, 0.45f) },
        { "Barra", new Vector3(3.12f, 1.45f, 4.12f) }, { "Biblioteca", new Vector3(1.18f, 1.9f, 0.32f) },
        { "Cajon", new Vector3(0.8f, 0.52f, 0.54f) }, { "Cajon2", new Vector3(0.8f, 0.52f, 0.54f) },
        { "Cama", new Vector3(1.68f, 1.0f, 2.1f) }, { "CocinaCompleta", new Vector3(4.64f, 2.39f, 5.48f) },
        { "Cuadro", new Vector3(0.46f, 0.45f, 0.26f) }, { "EstanteDePared", new Vector3(2.0f, 0.47f, 0.08f) },
        { "Heladera", new Vector3(0.72f, 1.8f, 0.76f) }, { "HeladeraAbrible", new Vector3(0.70f, 1.8f, 0.70f) },
        { "RoperoAbrible", new Vector3(1.24f, 2.0f, 0.62f) }, { "MesitaAbrible", new Vector3(0.5f, 0.6f, 0.44f) },
        { "CocinaHorno", new Vector3(0.76f, 1.12f, 0.66f) }, { "FregaderoCocina", new Vector3(0.8f, 0.4f, 0.5f) },
        { "BaldeTrapeador", new Vector3(0.5f, 0.86f, 0.4f) }, { "Horno", new Vector3(0.74f, 0.9f, 0.76f) },
        { "LamparaDePie", new Vector3(0.46f, 1.6f, 0.46f) }, { "MesaComedor", new Vector3(1.4f, 0.76f, 0.82f) },
        { "MesaDeAcero", new Vector3(0.64f, 0.9f, 1.6f) }, { "MesaDeCentro", new Vector3(1.0f, 0.45f, 1.0f) },
        { "MesaDeLuz", new Vector3(0.52f, 0.6f, 0.56f) }, { "MesaRestaurante", new Vector3(0.82f, 0.77f, 0.82f) },
        { "MuebleTV", new Vector3(1.7f, 1.23f, 0.72f) }, { "PisoBaldosas", new Vector3(4f, 0.05f, 4f) },
        { "Ropero", new Vector3(1.48f, 2.0f, 1.1f) }, { "Silla", new Vector3(0.4f, 0.9f, 0.46f) },
        { "Silla2", new Vector3(0.52f, 0.9f, 0.52f) }, { "Silla3", new Vector3(0.58f, 0.9f, 0.64f) },
        { "SillaComedor", new Vector3(0.44f, 0.95f, 0.46f) }, { "Sofa", new Vector3(2.4f, 1.05f, 0.88f) },
        { "Taburete", new Vector3(0.52f, 0.75f, 0.52f) }, { "Taburete2", new Vector3(0.42f, 0.75f, 0.42f) },
        { "Lavabo", new Vector3(0.75f, 0.78f, 0.67f) }, { "Espejo", new Vector3(0.6f, 0.6f, 0.05f) },
        { "Banera", new Vector3(1.7f, 0.65f, 0.74f) }, { "Inodoro", new Vector3(0.48f, 0.75f, 0.61f) },
        { "Libro", new Vector3(0.17f, 0.036f, 0.24f) }, { "Libro2", new Vector3(0.17f, 0.036f, 0.24f) },
        { "Botella", new Vector3(0.075f, 0.346f, 0.075f) }, { "Botella2", new Vector3(0.075f, 0.346f, 0.075f) },
        { "Olla", new Vector3(0.35f, 0.18f, 0.27f) },
        { "Lavarropas", new Vector3(0.6f, 0.85f, 0.6f) }, { "EstanteBano", new Vector3(0.62f, 1.76f, 0.34f) },
        { "CestoRopa", new Vector3(0.45f, 0.6f, 0.45f) }, { "MuebleBano", new Vector3(0.8f, 0.84f, 0.42f) },
        { "Balanza", new Vector3(0.3f, 0.05f, 0.3f) }, { "PapeleraBano", new Vector3(0.24f, 0.3f, 0.24f) },
        { "EscobillaBano", new Vector3(0.12f, 0.44f, 0.12f) }, { "PortaRollo", new Vector3(0.13f, 0.14f, 0.13f) },
        { "AlfombraBano", new Vector3(0.9f, 0.02f, 0.55f) }, { "CortinaDucha", new Vector3(1.74f, 2.4f, 0.12f) },
    };

    static void ResetModelCount()
    {
        modelMats = null;
        bodyVariant = 0;
        modelsFound = 0;
        modelsMissing = 0;
        missingNames.Clear();
    }

    static string ModelReport()
    {
        if (modelsFound + modelsMissing == 0) return "";
        string r = "\n\nModelos 3D usados: " + modelsFound + ".";
        if (modelsMissing > 0)
            r += "\nNo se encontraron (se usó un cubo en su lugar): " + string.Join(", ", missingNames) +
                 ".\nCopia los FBX en " + ModelDir + " y vuelve a construir.";
        return r;
    }

    // Crea el modelo en el origen, con su collider. Si no está el FBX, crea una caja del mismo tamaño.
    // meshCollider: para muebles con huecos (barra y cocina en L), así se puede caminar por dentro.
    static GameObject SpawnModel(string model, Material fallback, bool meshCollider, bool addCollider = true)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelDir + model + ".fbx");
        GameObject go;
        if (asset != null)
        {
            modelsFound++;
            go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            go.name = model;
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            ApplyModelMaterials(go, model);
            if (!addCollider) { }
            else if (meshCollider)
            {
                foreach (MeshFilter mf in go.GetComponentsInChildren<MeshFilter>())
                    mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
            }
            else
            {
                Bounds b = new Bounds(Vector3.zero, Vector3.zero);
                bool first = true;
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
                {
                    if (first) { b = r.bounds; first = false; }
                    else b.Encapsulate(r.bounds);
                }
                var col = go.AddComponent<BoxCollider>();
                col.center = b.center;
                col.size = b.size;
            }
        }
        else
        {
            modelsMissing++;
            missingNames.Add(model);
            Vector3 s = ModelSize.ContainsKey(model) ? ModelSize[model] : new Vector3(0.5f, 0.5f, 0.5f);
            go = new GameObject(model + " (cubo: falta el FBX)");
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Cubo";
            cube.transform.SetParent(go.transform, false);
            cube.transform.localPosition = new Vector3(0f, s.y / 2f, 0f);
            cube.transform.localScale = s;
            cube.GetComponent<Renderer>().sharedMaterial = fallback;
        }
        return go;
    }

    // Pone un mueble. pos = centro de la base; yaw = hacia dónde mira el frente (0 norte, 90 este, 180 sur, -90 oeste).
    static GameObject Model(string model, Vector3 pos, float yaw, Material fallback, Transform parent, bool meshCollider = false)
    {
        GameObject go = SpawnModel(model, fallback, meshCollider);
        go.transform.SetParent(parent != null ? parent : level, false);
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw + ModelYawOffset, 0f));
        return go;
    }

    // Mueble con piezas que se abren (modelo con Cuerpo, Puerta* y Cajon*). Si falta, usa el modelo de respaldo.
    static GameObject OpenableModel(string model, string fallbackModel, Vector3 pos, float yaw, Material fallback, Transform parent)
    {
        if (!HasModel(model)) return Model(fallbackModel, pos, yaw, fallback, parent);
        GameObject go = SpawnModel(model, fallback, false, false);
        go.transform.SetParent(parent != null ? parent : level, false);
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw + ModelYawOffset, 0f));
        Light inner = null;
        if (model.StartsWith("Heladera"))
        {
            var lg = new GameObject("Luz interior");
            lg.transform.SetParent(go.transform, false);
            lg.transform.localPosition = new Vector3(0f, 1.15f, -0.05f);
            inner = lg.AddComponent<Light>();
            inner.type = LightType.Point;
            inner.color = new Color(0.92f, 0.96f, 1f);
            inner.intensity = 0.35f;     // suave: antes quemaba todo de blanco
            inner.range = 1.0f;
            inner.shadows = LightShadows.None;
            inner.enabled = false;
        }
        foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
        {
            if (t == go.transform || t.GetComponent<MeshFilter>() == null) continue;
            if (t.name.StartsWith("Cuerpo")) { t.gameObject.AddComponent<BoxCollider>(); continue; }
            bool door = t.name.StartsWith("Puerta"), drawer = t.name.StartsWith("Cajon");
            if (!door && !drawer) continue;
            t.gameObject.AddComponent<BoxCollider>();
            var a = t.gameObject.AddComponent<Abrible>();
            a.furniture = go.transform;
            a.kind = drawer ? Abrible.Kind.Cajon : Abrible.Kind.Bisagra;
            a.innerLight = inner;
            if (t.name.StartsWith("PuertaHorno")) { a.axis = Vector3.right; a.angle = 82f; a.label = "el horno"; }
            else if (t.name.StartsWith("PuertaFreezer")) a.label = "el freezer";
            else if (t.name.StartsWith("PuertaHeladera")) a.label = "la heladera";
            else if (drawer) a.label = "el cajón";
            else if (model.StartsWith("Ropero")) a.label = "el ropero";
        }
        return go;
    }

    // Mueble fuera de lugar hecho con un modelo: se crea tirado y guarda su lugar correcto.
    static GameObject MakeMessyModel(Transform parent, string display, string model, Material fallback,
                                     Vector3 messyPos, Vector3 messyEuler, Vector3 targetPos, float targetYaw)
    {
        GameObject go = SpawnModel(model, fallback, false);
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(messyPos, Quaternion.Euler(messyEuler.x, messyEuler.y + ModelYawOffset, messyEuler.z));
        go.name = "Fuera de lugar: " + display;
        var m = go.AddComponent<Messy>();
        m.displayName = display;
        m.targetPos = targetPos;
        m.targetEuler = new Vector3(0f, targetYaw + ModelYawOffset, 0f);
        return go;
    }

    static void MakePlayer(Vector3 pos, float yaw)
    {
        GameObject player = new GameObject("Jugador (Tomás)");
        player.transform.position = pos;
        player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0f, 0.9f, 0f); cc.stepOffset = 0.3f;

        GameObject camGo = new GameObject("Cámara");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0f, 1.62f, 0f);
        Camera cam = camGo.AddComponent<Camera>();
        EnablePostOnCamera(camGo);
        cam.nearClipPlane = 0.05f;
        cam.fieldOfView = 70f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.055f, 0.08f);
        camGo.AddComponent<AudioListener>();

        // Trapeador en la mano: el palo entra por la derecha y la cabeza queda abajo, delante
        GameObject mop = new GameObject("Trapeador");
        mop.transform.SetParent(camGo.transform, false);
        if (HasModel("HerramientaTrapeador"))
        {
            Vector3 head = new Vector3(0.17f, -0.28f, 0.68f);
            Vector3 dir = new Vector3(0.16f, 0.3f, -0.94f).normalized;  // de la cabeza hacia la mano (abajo a la derecha)
            mop.transform.localPosition = head + dir * 0.55f;           // la mano: aquí gira al trapear
            // Los hilos se deforman en el juego: el modelo tiene que poder leerse (Read/Write)
            var imp = AssetImporter.GetAtPath(ModelDir + "HerramientaTrapeador.fbx") as ModelImporter;
            if (imp != null && !imp.isReadable) { imp.isReadable = true; imp.SaveAndReimport(); }
            GameObject m = SpawnModel("HerramientaTrapeador", mMetal, false, false);
            m.transform.SetParent(mop.transform, false);
            m.transform.localPosition = -dir * 0.55f;
            m.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir);
            // Las hebras caen hacia abajo y adelante, como arrastradas por el piso
            foreach (Transform t in m.GetComponentsInChildren<Transform>(true))
            {
                if (!t.name.StartsWith("Hebra")) continue;
                Vector3 pivot = m.transform.position;
                Vector3 want = camGo.transform.TransformDirection(new Vector3(-0.08f, -0.72f, 0.69f).normalized);
                Quaternion delta = Quaternion.FromToRotation(-m.transform.up, want);
                t.rotation = delta * t.rotation;
                t.position = pivot + delta * (t.position - pivot);
            }
            m.AddComponent<MopStrands>();   // las telas se balancean al moverse
            ViewOnly(m);
        }
        else
        {
            mop.transform.localPosition = new Vector3(0.3f, -0.35f, 0.3f);
            ViewPart(PrimitiveType.Cylinder, mop.transform, new Vector3(0f, 0f, 0.2f), Quaternion.Euler(-70f, 0f, 0f), new Vector3(0.025f, 0.5f, 0.025f), mMetal).name = "Palo";
            ViewPart(PrimitiveType.Cube, mop.transform, new Vector3(0f, -0.17f, 0.67f), Quaternion.identity, new Vector3(0.3f, 0.05f, 0.12f), Mat("Mopa", new Color(0.37f, 0.53f, 0.72f))).name = "Mopa";
            Material strands = Mat("MopaHebras", new Color(0.82f, 0.84f, 0.86f));
            for (int i = 0; i < 9; i++)
            {
                float hx = -0.13f + i * 0.0325f;
                ViewPart(PrimitiveType.Cube, mop.transform, new Vector3(hx, -0.24f, 0.67f + ((i % 2) * 0.02f - 0.01f)),
                    Quaternion.Euler((i % 3 - 1) * 8f, 0f, (i % 2 == 0 ? 6f : -6f)), new Vector3(0.022f, 0.12f, 0.1f), strands).name = "Hebra";
            }
        }

        // Esponja en la mano
        GameObject sponge;
        if (HasModel("HerramientaEsponja"))
        {
            sponge = new GameObject("Esponja");
            sponge.transform.SetParent(camGo.transform, false);
            sponge.transform.localPosition = new Vector3(0.22f, -0.18f, 0.4f);
            sponge.transform.localRotation = Quaternion.Euler(25f, -20f, 8f);
            GameObject m = SpawnModel("HerramientaEsponja", Mat("Esponja", new Color(0.95f, 0.82f, 0.25f)), false, false);
            m.transform.SetParent(sponge.transform, false);
            m.transform.localPosition = Vector3.zero;
            m.transform.localRotation = Quaternion.identity;
            ViewOnly(m);
        }
        else
        {
            sponge = ViewPart(PrimitiveType.Cube, camGo.transform, new Vector3(0.28f, -0.3f, 0.45f), Quaternion.Euler(10f, -15f, 0f), new Vector3(0.14f, 0.07f, 0.1f), Mat("Esponja", new Color(0.95f, 0.82f, 0.25f)));
            sponge.name = "Esponja";
            GameObject scrubSide = ViewPart(PrimitiveType.Cube, sponge.transform, new Vector3(0f, 0.65f, 0f), Quaternion.identity, new Vector3(1f, 0.35f, 1f), Mat("EsponjaVerde", new Color(0.2f, 0.5f, 0.25f)));
            scrubSide.name = "Lado verde";
        }

        // Bolsa en la mano
        GameObject bag = ViewPart(PrimitiveType.Cube, camGo.transform, new Vector3(0.3f, -0.38f, 0.5f), Quaternion.identity, new Vector3(0.22f, 0.28f, 0.12f), Mat("Bolsa", new Color(0.08f, 0.09f, 0.11f)));
        bag.name = "Bolsa";

        var pc = player.AddComponent<PlayerController>();
        pc.cam = camGo.transform;
        pc.mopModel = mop;
        pc.spongeModel = sponge;
        pc.bagModel = bag;
    }

    // Cuarto con su procedimiento de limpieza (rectángulo en x, z)
    static void MakeRoom(Transform parent, string name, string article, float x1, float z1, float x2, float z2)
    {
        var go = new GameObject("Cuarto: " + name);
        go.transform.SetParent(parent);
        go.transform.position = new Vector3((x1 + x2) / 2f, 0f, (z1 + z2) / 2f);
        Room r = go.AddComponent<Room>();
        r.roomName = name;
        r.article = article;
        r.min = new Vector2(x1, z1);
        r.max = new Vector2(x2, z2);
    }

    static GameManager MakeGameManager(Light siren, Light flicker)
    {
        var go = new GameObject("GameManager");
        var gm = go.AddComponent<GameManager>();
        gm.sirenLight = siren;
        gm.flickerLight = flicker;
        gm.hudTitleFont = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fuentes/DejaVuSerif-Bold.ttf");
        gm.hudUiFont = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fuentes/DejaVuSansCondensed-Bold.ttf");
        gm.hudBodyFont = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fuentes/DejaVuSans.ttf");
        MakePolice(gm);
        return gm;
    }

    // Policía de la escena de arresto: modelo con la animación "Golpe" (importada como Legacy para
    // poder reproducirla cuadro a cuadro desde el GameManager). Queda apagado hasta el arresto.
    static void MakePolice(GameManager gm)
    {
        if (!HasModel("Policia")) return;
        var imp = AssetImporter.GetAtPath(ModelDir + "Policia.fbx") as ModelImporter;
        if (imp != null && (imp.animationType != ModelImporterAnimationType.Legacy || !imp.importAnimation))
        {
            imp.animationType = ModelImporterAnimationType.Legacy;
            imp.importAnimation = true;
            imp.SaveAndReimport();
        }
        GameObject go = SpawnModel("Policia", mMetal, false, false);
        go.name = "Policía (escena de arresto)";
        go.transform.SetParent(level, false);
        var lg = new GameObject("Linterna del policía");
        lg.transform.SetParent(go.transform, false);
        lg.transform.localPosition = new Vector3(0.2f, 1.5f, 0.6f);
        Light l = lg.AddComponent<Light>();
        l.type = LightType.Spot;
        l.color = new Color(1f, 0.95f, 0.85f);
        l.intensity = 0f;
        l.range = 9f;
        l.spotAngle = 36f;
        l.shadows = LightShadows.Soft;
        gm.police = go.transform;
        gm.policeWalkLen = 1.0f;      // Policia.fbx: caminata 0-1 s, guardia 1,033 s, patada pega a 1,7 s
        gm.policeStance = 31f / 30f;
        gm.policeImpact = 1.7f;
        gm.policeLight = l;
        go.SetActive(false);
    }

    // Textura de mancha generada por código (manchas oscuras, sin detalles explícitos).
    static Texture2D StainTexture()
    {
        string path = Gen + "/ManchaTex.asset";
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;

        const int N = 256;
        var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "ManchaTex", wrapMode = TextureWrapMode.Clamp };
        var rng = new System.Random(11);
        var blobs = new Vector3[16];
        for (int i = 0; i < blobs.Length; i++)
        {
            double a = rng.NextDouble() * Mathf.PI * 2, d = rng.NextDouble() * 70;
            blobs[i] = new Vector3(128 + (float)(System.Math.Cos(a) * d), 128 + (float)(System.Math.Sin(a) * d), 25 + (float)rng.NextDouble() * 45);
        }
        Color baseCol = new Color(0.23f, 0.10f, 0.08f);
        var px = new Color[N * N];
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float alpha = 0f;
                foreach (var b in blobs)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(b.x, b.y)) / b.z;
                    alpha = Mathf.Max(alpha, Mathf.Clamp01(1.3f - dist * 1.3f));
                }
                Color c = baseCol;
                c.a = Mathf.Clamp01(alpha) * 0.95f;
                px[y * N + x] = c;
            }
        tex.SetPixels(px);
        tex.Apply();
        AssetDatabase.CreateAsset(tex, path);
        return tex;
    }
}
#endif
