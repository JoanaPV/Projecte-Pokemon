using Microsoft.EntityFrameworkCore;

public class PokemonService
{
    private PokemonContext _context;

    public PokemonService(PokemonContext context)
    {
        _context = context;
    }

    public Pokemon retornarUnPokemon(int idPokemon)
    {
        Pokemon p = _context.Pokemons.Find(idPokemon);
        return p;
    }

    public List<Pokemon> LlistarPokemons()
    {
        return _context.Pokemons.ToList();
    }

    public void GuanyarExperiencia(int idPokemon, int exp)
    {
        Pokemon p = _context.Pokemons.Find(idPokemon);

        if (p!= null)
        {
            p.Experiencia += exp;
            int nivellsPujats = p.Experiencia / 100;

            if (nivellsPujats > 0)
            {
                p.pujarNivell(nivellsPujats);
                p.PuntsVidaMaxims += nivellsPujats * 10;
                p.PuntsVida = p.PuntsVidaMaxims;
                p.Experiencia = p.Experiencia % 100;
            }
            _context.SaveChanges();
        }
    }

    public void RebreDany(int idPokemon, int dany)
    {
        Pokemon p = _context.Pokemons.Find(idPokemon);

        if (p != null)
        {
            p.PuntsVida -= dany;
            p.debilitar();

            _context.SaveChanges();
        }
    }

    public void Curar(int idPokemon)
    {
        Pokemon p = _context.Pokemons.Find(idPokemon);

        if (p != null)
        {
            p.PuntsVida = p.PuntsVidaMaxims;
            p.EstaDebilitat = false;

            _context.SaveChanges();
        }
    }

    public List<Pokemon> EquipActiu(int idEntrenador)
    {
        List<Pokemon> equipActiu = _context.Pokemons
        .Where(p => !p.EstaDebilitat)
        .Where(p=> p.entrenador.EntrenadorId == idEntrenador)
        .ToList();
        return equipActiu;
    }

    public bool AprendreMoviment(int pokemonId, int movimentId)
    {
        var pokemon = _context.Pokemons
            .Include(p => p.MovimentsApresos)
            .FirstOrDefault(p => p.PokemonId == pokemonId);

        if (pokemon == null) return false;

        if (pokemon.MovimentsApresos.Count >= 4) return false;

        if (pokemon.MovimentsApresos.Any(m => m.MovimentId == movimentId)) return false;

        var mov = _context.Moviments.Find(movimentId);
        if (mov == null) return false;

        pokemon.MovimentsApresos.Add(mov);

        _context.SaveChanges();
        Console.WriteLine($"{pokemon.Nom} ha après {mov.nom}");

        return true;
    }


    public bool OblidarMoviment(int idPokemon, int idMoviment)
    {
         Pokemon pokemonAct = _context.Pokemons
            .Include(p => p.MovimentsApresos)
            .FirstOrDefault(p => p.PokemonId == idPokemon);
        if (pokemonAct == null)
            return false;
        // Evitar duplicats
        if (pokemonAct.MovimentsApresos.Any(m => m.MovimentId != idMoviment))
            return false;
        Moviment mov = _context.Moviments.Find(idMoviment);
        if (mov == null)
            return false;
        pokemonAct.MovimentsApresos.Remove(mov);
        _context.SaveChanges();
        return true;
    }

    public List<Moviment> LlistarMovimentsDisponibles(int idPokemon)
    {
        List<Moviment> movimentsPokemon = _context.Moviments
            .Where(m => m.pokemonsAmbAquestMoviment
            .Any(p => p.PokemonId == idPokemon))
            .ToList();
        return movimentsPokemon;
    }

    public bool PotEvolucionar(int idPokemon)
    {
        Pokemon p = _context.Pokemons
            .Include(p => p.evolucioSeguent)
            .FirstOrDefault(p => p.PokemonId == idPokemon);

        if (p == null)
            return false;

        if (p.evolucioSeguent == null || !p.evolucioSeguent.Any())
            return false;

        return p.Nivell >= p.nivellEvolucio;
    }
    public Pokemon Evolucionar(int idPokemon)
    {
        if (!PotEvolucionar(idPokemon))
            return null;

        Pokemon p = _context.Pokemons
            .Include(p => p.MovimentsApresos)
            .Include(p => p.evolucioSeguent)
            .Include(p => p.entrenador)
            .FirstOrDefault(p => p.PokemonId == idPokemon);

        if (p == null)
            return null;

        Pokemon evo = p.evolucioSeguent.FirstOrDefault();
        if (evo == null)
            return null;

        Pokemon evolucionat = new Pokemon
        {
            Nom = evo.Nom,
            Tipus = evo.Tipus,
            Nivell = p.Nivell,
            Experiencia = p.Experiencia,
            PuntsVidaMaxims = (int)(p.PuntsVidaMaxims * 1.5),
            PuntsVida = (int)(p.PuntsVidaMaxims * 1.5),
            entrenador = p.entrenador,
            evolucioPrevia = { p },
            evolucioSeguent = evo.evolucioSeguent,
            nivellEvolucio = evo.nivellEvolucio,
            MovimentsApresos = p.MovimentsApresos
                .Where(m => m.tipusMoviment == evo.Tipus || m.tipusMoviment == TipusPokemon.NORMAL)
                .ToList()
        };
        Console.WriteLine($" {p.Nom} ha evolucionat {evolucionat.Nom}!");

        Entrenador e = _context.Entrenadors
            .Include(x => x.pokemons)
            .FirstOrDefault(x => x.EntrenadorId == p.entrenador.EntrenadorId);

        if (e != null)
        {
            e.pokemons.Remove(p);
            e.pokemons.Add(evolucionat);
        }

        _context.Pokemons.Remove(evo);
        _context.Pokemons.Add(evolucionat);
        _context.SaveChanges();

        return evolucionat;
    }

    private Pokemon TrobarPrimer(Pokemon p)
    {
        if (p.evolucioPrevia == null || !p.evolucioPrevia.Any())
            return p;

        return TrobarPrimer(p.evolucioPrevia.First());
    }

    private void AfegirEndavant(Pokemon p, List<Pokemon> llista)
    {
        if (p == null)
            return;

        llista.Add(p);

        if (p.evolucioSeguent == null || !p.evolucioSeguent.Any())
            return;

        AfegirEndavant(p.evolucioSeguent.First(), llista);
    }


    public List<Pokemon> CadenaEvolutiva(int idPokemon)
    {
        Pokemon p = _context.Pokemons
            .Include(p => p.evolucioPrevia)
            .Include(p => p.evolucioSeguent)
            .FirstOrDefault(p => p.PokemonId == idPokemon);

        if (p == null)
            return null;

        Pokemon primer = TrobarPrimer(p);

        List<Pokemon> cadena = new List<Pokemon>();
        AfegirEndavant(primer, cadena);

        return cadena;
    }




}