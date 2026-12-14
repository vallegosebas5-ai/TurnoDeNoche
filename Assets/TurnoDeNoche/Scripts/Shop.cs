using UnityEngine;

// Herramientas que se compran con el dinero de cada trabajo (pestaña TIENDA de la tablet).
public static class Shop
{
    public struct Item
    {
        public string name;
        public string desc;
        public string icon;
        public int max;
        public int basePrice;

        public Item(string name, string icon, string desc, int max, int basePrice)
        {
            this.name = name;
            this.icon = icon;
            this.desc = desc;
            this.max = max;
            this.basePrice = basePrice;
        }
    }

    public static readonly Item[] Items =
    {
        new Item("Trapeador industrial", "T", "Limpias un 30 % más rápido por cada nivel.", 3, 150),
        new Item("Zapatillas cómodas", "Z", "Te mueves un 12 % más rápido por cada nivel.", 2, 120),
        new Item("Linterna UV", "UV", "Tecla F: revela manchas ocultas que el ojo no ve.", 1, 300),
        new Item("Escáner de pruebas", "E", "Indica dirección y distancia de la prueba más cercana.", 1, 450),
        new Item("Carro de transporte", "C", "Cargar un cuerpo te frena un 20 % menos.", 1, 400),
        new Item("Paños de microfibra", "M", "El trapeador y la esponja se ensucian un 40 % más lento.", 1, 250),
        new Item("Bolsas para cadáveres", "B", "Los cuerpos no gotean sangre mientras los cargas.", 1, 350),
        new Item("Cubrebotas", "CB", "No dejas huellas de barro al entrar desde afuera.", 1, 200),
    };

    public static int Level(int i)
    {
        SaveState s = SaveData.S;
        switch (i)
        {
            case 0: return s.mopLevel;
            case 1: return s.shoeLevel;
            case 2: return s.uvLamp ? 1 : 0;
            case 3: return s.scanner ? 1 : 0;
            case 4: return s.cart ? 1 : 0;
            case 5: return s.microfiber ? 1 : 0;
            case 6: return s.bodyBag ? 1 : 0;
            default: return s.shoeCovers ? 1 : 0;
        }
    }

    // El precio sube un 50 % cada vez que se compra la misma herramienta.
    public static int Price(int i)
    {
        return Mathf.RoundToInt(Items[i].basePrice * Mathf.Pow(1.5f, Level(i)) / 10f) * 10;
    }

    public static bool Buy(int i)
    {
        SaveState s = SaveData.S;
        if (Level(i) >= Items[i].max) return false;
        int price = Price(i);
        if (s.money < price) return false;

        s.money -= price;
        switch (i)
        {
            case 0: s.mopLevel++; break;
            case 1: s.shoeLevel++; break;
            case 2: s.uvLamp = true; break;
            case 3: s.scanner = true; break;
            case 4: s.cart = true; break;
            case 5: s.microfiber = true; break;
            case 6: s.bodyBag = true; break;
            default: s.shoeCovers = true; break;
        }
        SaveData.Save();
        return true;
    }
}
