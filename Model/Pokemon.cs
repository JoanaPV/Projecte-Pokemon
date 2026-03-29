using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class Pokemon
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PokemonId { get; set; }

    [Required]
    [StringLength(50)]
    public string Nom { get; set; }

    [Required]
    public TipusPokemon Tipus { get; set; }

    [DefaultValue(5)]
    [Range(1, 100)]
    public int Nivell { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int PuntsVida { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int PuntsVidaMaxims { get; set; }

    [DefaultValue(0)]
    [Range(0, int.MaxValue)]
    public int Experiencia { get; set; }

    [DefaultValue(false)]
    public bool EstaDebilitat { get; set; }

    [Range(1, 101)]
    public int nivellEvolucio { get; set; }

    // MANY TO ONE
    public virtual Entrenador? entrenador { get; set; }

    //MANY TO MANY
    [Range(0,4)]
    public virtual ICollection<Moviment> MovimentsApresos { get; set; } = new List<Moviment>();

    //public virtual Pokemon evolucioPrevia { get; set; } 
    public virtual ICollection<Pokemon> evolucioPrevia { get; set; } = new List<Pokemon>();
    public virtual ICollection<Pokemon> evolucioSeguent { get; set; } = new List<Pokemon>();

    public void debilitar()
    {
        if(PuntsVida <= 0)
        {
            EstaDebilitat = true;
            PuntsVida = 0;
        }
    }

    public void pujarNivell(int lvl)
    {
        Nivell += lvl;
    }

    public override string ToString()
    {
        return $"[{PokemonId}] {Nom} (Tipus: {Tipus})\n" +
               $" - Nivell: {Nivell}\n" +
               $" - PV: {PuntsVida}/{PuntsVidaMaxims}\n" +
               $" - EXP: {Experiencia}\n" +
               $" - Debilitat: {EstaDebilitat}\n";
    }
}

public enum TipusPokemon
{
    FOC,
    AIGUA,
    PLANTA,
    ELECTRIC,
    NORMAL
}


