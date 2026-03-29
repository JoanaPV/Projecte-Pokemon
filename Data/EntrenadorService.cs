using System;

public class EntrenadorService
{
    private PokemonContext _context;

    public EntrenadorService(PokemonContext ctx)
    {
        _context = ctx;
    }

    public List<Entrenador> llistarEntrenadors()
    {
        List<Entrenador> listaEntrenadores = _context.Entrenadors.ToList();
        return listaEntrenadores;
    }

    public bool AddPokemon(int idEntrenador, Pokemon Pokemon)
    {
        Entrenador e = _context.Entrenadors.Find(idEntrenador);
        int count = _context.Pokemons.Count(p => p.entrenador.EntrenadorId == idEntrenador);
        if (e == null || count == 6)
        {
            return false;
        }
        else
        {
            e.pokemons.Add(Pokemon);
            Pokemon.entrenador = e;
            _context.SaveChanges();
            return true;
        }
    }

    public Pokemon PokemonActiu(int idEntrenador, int idCombat)
    {
        var combat = _context.Combats.Find(idCombat);
        var entrenadors = combat.Entrenadors.ToList();
        var e1 = entrenadors[0];
        var e2 = entrenadors[1];

        if (e1.EntrenadorId == idEntrenador)
            return _context.Pokemons.Find(combat.IdPokemonActiu1);

        if (e2.EntrenadorId == idEntrenador)
            return _context.Pokemons.Find(combat.IdPokemonActiu2);

        return null;
    }
}