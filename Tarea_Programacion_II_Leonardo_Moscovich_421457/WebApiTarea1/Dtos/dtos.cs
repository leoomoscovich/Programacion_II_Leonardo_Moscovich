namespace WebApiTarea1.Dtos
{
    public class FacturaPostDto
    {
        
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int IdCliente { get; set; }
        public int IdFormaPago { get; set; }
        public List<ItemDto> Detalles { get; set; } = new();
    }

    public class ItemDto
    {
        public int IdArticulo { get; set; }
        public int Cantidad { get; set; }
    }
}
