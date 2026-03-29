using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 public class Entrenador
 {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int EntrenadorId { get; set; }

    [Required]
    [StringLength(50)]
    [MinLength(2)]
    public string Nom { get; set; }

    [Required]
    [StringLength(100)]
    public string Cognoms { get; set; }

    [DefaultValue(0)]
    [Range(0,8)]
    public int Medalles { get; set; }

    [DefaultValue(1500)]
    [Range(0, int.MaxValue)]
    public int DinersPokedollars { get; set; }

    // ONE TO MANY
    public virtual ICollection<Pokemon> pokemons { get; set; } = new List<Pokemon>();

    //MANY TO MANY
    //Combat on participa
    public virtual ICollection<Combat> combats { get; set; } = new List<Combat>();
    //Combats guanyats
    public virtual ICollection<Combat> combatsGuanyats { get; set; } = new List<Combat>();

    public override string ToString()
    {
        return $"Entrenador #{EntrenadorId}\n" +
               $" - Nom: {Nom} {Cognoms}\n" +
               $" - Medalles: {Medalles}\n" +
               $" - Diners: {DinersPokedollars}₽";
    }


}

