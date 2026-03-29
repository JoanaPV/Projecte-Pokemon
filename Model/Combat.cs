using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Combat
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdCombat { get; set; }

    [DefaultValue(1)]
    [Range(0, int.MaxValue)]
    public int Torn { get; set; } = 1;
    public EstatCombat EstatCombat { get; set; } = EstatCombat.EN_CURS;

    public int IdPokemonActiu1 { get; set; }
    public int IdPokemonActiu2 { get; set; }

    [Required]
    public DateTime DataInici { get; set; } = DateTime.Now;
    public DateTime DataFi { get; set; }

    // MANY TO MANY
    public virtual ICollection<Entrenador> Entrenadors { get; set; }
    // MANY TO ONE
    public virtual Entrenador? Guanyador { get; set; }

    public string ToString()
    {
        return $"Combat #{IdCombat}\n" +
               $" - Torn: {Torn}\n" +
               $" - Estat: {EstatCombat}\n" +
               $" - Data Inici: {DataInici}\n" +
               $" - Data Fi: {DataFi}\n" +
               $" - Entrenadors: {string.Join(", ", Entrenadors.Select(e => e.Nom))}\n" +
               $" - Guanyador: {Guanyador.Nom}";
    }
}
public enum EstatCombat
{
    EN_CURS,
    FINALITZAT
}

