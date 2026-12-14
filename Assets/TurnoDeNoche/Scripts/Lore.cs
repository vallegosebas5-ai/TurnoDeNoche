// Textos de la historia: casos y documentos secretos (se ven en el EXPEDIENTE de la tablet).
public static class Lore
{
    public struct Doc
    {
        public string title, body, note;
        public Doc(string title, string body, string note)
        {
            this.title = title; this.body = body; this.note = note;
        }
    }

    public static readonly string[] CaseTitles = { "El contador", "La Gaviota", "La casa del lago", "Hora cero" };

    public static readonly Doc[] Docs =
    {
        new Doc("LIBRO DE CUENTAS · PÁGINA 47",
            "12/11 · Puerto, contenedor 8 · $40.000 → R.\n" +
            "19/11 · Comisaría, «favor» (A. F.) · $15.000 → R.\n" +
            "26/11 · Mantenimiento del silencio · $8.000 → R.\n\n" +
            "Al margen, a lápiz: un pequeño reloj dibujado, con las agujas en las 3:06.",
            "Tomás guarda la hoja en el bolsillo. No es una de las pruebas que pidió el cliente."),
        new Doc("CAJA DE FÓSFOROS · RESTAURANTE LA GAVIOTA",
            "En la tapa, dibujado con tinta, el mismo reloj de los sobres del cliente, con las agujas en las 3:06.\n\n" +
            "Adentro, escrito a mano: «Mesa 5. Ferrán trae el dinero. Que no salga nadie».\n" +
            "Faltan tres fósforos.",
            "Tomás guarda la caja. El Relojero estuvo en esa reunión: no es solo un cliente."),
        new Doc("CARPETA ROJA · «HORA CERO»",
            "Una lista escrita a máquina. Cada nombre tiene una hora al lado.\n\n" +
            "· El contador, Marina 14 — CERRADO\n" +
            "· Mesa 5, La Gaviota — CERRADO\n" +
            "· Cmo. A. Ferrán — 2:00 · pendiente\n" +
            "· T. Arce, limpieza — 3:06\n\n" +
            "Abajo, a mano, con la letra de Ferrán: «El que limpia lo ve todo. Cuando no quede nada que limpiar, se limpia al que limpia».",
            "Tomás lee su propio nombre. Las 3:06 no son una firma: son una hora. La suya."),
    };
}
