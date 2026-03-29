using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Moviment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MovimentId { get; set; }
    [Required]
    [StringLength(50)]
    [MinLength(2)]
    public string nom { get; set; }
    [Required]
    public TipusPokemon tipusMoviment { get; set; }

    [Range(10,151)]
    public int potencia { get; set; }

    [Range(50, 101)]
    public int precisio { get; set; }

    //MANY TO MANY
    public virtual ICollection<Pokemon> pokemonsAmbAquestMoviment { get; set; } = new List<Pokemon>();

    public string ToString()
    {
        return $"{nom} ({tipusMoviment}) - Potència: {potencia}, Precisió: {precisio}%";
    }
}

