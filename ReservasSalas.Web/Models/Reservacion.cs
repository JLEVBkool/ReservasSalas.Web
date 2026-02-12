public class Reservacion
{
    public int Id { get; set; }
    public int SalaId { get; set; }
    public int GrupoId { get; set; }
    public DateTime FechaInicio { get; set; } = DateTime.Now;
    public DateTime FechaFin { get; set; } = DateTime.Now.AddHours(1);
    public Sala? Sala { get; set; }
    public Grupo? Grupo { get; set; }
}
