namespace VeterinariaAppWeb.Models
{
    public class Producto
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Imagen { get; set; }
        public decimal Precio { get; set; }
        public int CategoriaID { get; set; }
        public string Estado { get; set; }

        public Producto()
        {
        }

        public Producto(int iD, string nombre, string descripcion, string imagen, decimal precio, int categoriaID, string estado)
        {
            ID = iD;
            Nombre = nombre;
            Descripcion = descripcion;
            Imagen = imagen;
            Precio = precio;
            CategoriaID = categoriaID;
            Estado = estado;
        }

        public Producto(string nombre, string descripcion, string imagen, decimal precio, int categoriaID, string estado)
        {
            Nombre = nombre;
            Descripcion = descripcion;
            Imagen = imagen;
            Precio = precio;
            CategoriaID = categoriaID;
            Estado = estado;
        }
    }
}
