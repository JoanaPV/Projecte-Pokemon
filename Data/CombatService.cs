using Microsoft.EntityFrameworkCore;
using System;

namespace JoanaActDefPokemon.Data
{
    public class CombatService
    {
        private PokemonContext _context;

        public CombatService(PokemonContext ctx)
        {
            _context = ctx;
        }

        public Combat IniciarCombat(int idEntr1,int idEntr2)
        {
            var combat=new Combat();
            Entrenador e1 = _context.Entrenadors
                .Include(e => e.pokemons)
                .FirstOrDefault(e => e.EntrenadorId == idEntr1);

            Entrenador e2 = _context.Entrenadors
                .Include(e => e.pokemons)
                .FirstOrDefault(e => e.EntrenadorId == idEntr2);

            if (e1 != null && e2 != null && e1.pokemons.Any(p => !p.EstaDebilitat) &&
                e2.pokemons.Any(p => !p.EstaDebilitat))
            {
                combat = new Combat
                {
                    Torn = new Random().Next(1, 3),
                    EstatCombat = EstatCombat.EN_CURS,
                    DataInici = DateTime.Now,
                    Entrenadors = new List<Entrenador> { e1, e2 },
                    IdPokemonActiu1 = _context.Pokemons.First(p => p.entrenador.EntrenadorId == idEntr1).PokemonId,
                    IdPokemonActiu2 = _context.Pokemons.First(p => p.entrenador.EntrenadorId == idEntr2).PokemonId
                };

                _context.Combats.Add(combat);
                _context.SaveChanges();

            }
            return combat;

        }

        public string UsarMoviment(int idCombat, int idAtacant, int idDefensor, int idMoviment)
        {
            var atacant = _context.Pokemons
                .Include(p => p.MovimentsApresos)
                .FirstOrDefault(p => p.PokemonId == idAtacant);

            var defensor = _context.Pokemons
                .Find(idDefensor);

            var moviment = _context.Moviments.Find(idMoviment);

            MovimentService ms = new MovimentService(_context);

            if (atacant == null || defensor == null || moviment == null)
                return "Dades incorrectes";

            if (atacant.EstaDebilitat)
                CanviarPokemon(idCombat, atacant.entrenador.EntrenadorId, 
                    _context.Pokemons
                    .Where(p => p.entrenador.EntrenadorId == atacant.entrenador.EntrenadorId && !p.EstaDebilitat)
                    .First().PokemonId);

            if (!atacant.MovimentsApresos.Any(m => m.MovimentId == idMoviment))
                return "L'atacant no té aquest moviment";

            int tirada = new Random().Next(0, 101);
            if (tirada > moviment.precisio)
                return "L'atac ha fallat!";

            double danyBase = (moviment.potencia * atacant.Nivell) / 10.0;
            double efectivitat = ms.CalcularEfectivitat(moviment.tipusMoviment, defensor.Tipus);
            int danyFinal = (int)(danyBase * efectivitat);

            PokemonService pokemonService = new PokemonService(_context);
            pokemonService.RebreDany(defensor.PokemonId, danyFinal);

            string missatge = $"{atacant.Nom} usa {moviment.nom}! Causa {danyFinal} de dany!";

            if (efectivitat > 1)
                missatge += " És súper efectiu!";

            if (defensor.EstaDebilitat)
            {
                missatge += $" {defensor.Nom} ha quedat debilitat!";
                pokemonService.GuanyarExperiencia(atacant.PokemonId, defensor.Nivell * 50);
                atacant = pokemonService.Evolucionar(atacant.PokemonId);
            }

            _context.SaveChanges();
            return missatge;
        }

        public bool CanviarPokemon(int idCombat, int idEntrenador, int idPokemonNou)
        {
            var combat = _context.Combats
                .Include(c => c.Entrenadors)
                .FirstOrDefault(c => c.IdCombat == idCombat);

            if (combat == null)
                return false;

            var pokemon = _context.Pokemons
                .Include(p => p.entrenador)
                .FirstOrDefault(p => p.PokemonId == idPokemonNou);

            if (pokemon == null || pokemon.entrenador == null)
                return false;

            if (pokemon.entrenador.EntrenadorId != idEntrenador || pokemon.EstaDebilitat)
                return false;

            var entrenadors = combat.Entrenadors.ToList();
            var e1 = entrenadors[0];
            var e2 = entrenadors[1];

            var pokemonActiu1 = _context.Pokemons.Find(combat.IdPokemonActiu1);
            var pokemonActiu2 = _context.Pokemons.Find(combat.IdPokemonActiu2);
            if (e1 != null && e1.EntrenadorId == idEntrenador)
            {
                Console.WriteLine($"L'entrenador {e1.Nom} canviat Pokemon Actiu {pokemonActiu1.Nom} a {pokemon.Nom}");
                combat.IdPokemonActiu1 = idPokemonNou;
            }
            else if (e2 != null && e2.EntrenadorId == idEntrenador)
            {
                Console.WriteLine($"L'entrenador {e2.Nom} canviat Pokemon Actiu {pokemonActiu2.Nom} a {pokemon.Nom}");
                combat.IdPokemonActiu2 = idPokemonNou;
            }
            else
                return false; 

            _context.SaveChanges();
            return true;
        }

        public bool ComprovarFiCombat(int idCombat)
        {
            var combat = _context.Combats
                .Include(c => c.Entrenadors)
                .ThenInclude(e => e.pokemons)
                .FirstOrDefault(c => c.IdCombat == idCombat);

            if (combat == null || combat.Entrenadors.Count != 2)
                return false; 

            var entrenadors = combat.Entrenadors.ToList();
            var e1 = entrenadors[0];
            var e2 = entrenadors[1];

            bool actius1 = e1.pokemons.Any(p => !p.EstaDebilitat);
            bool actius2 = e2.pokemons.Any(p => !p.EstaDebilitat);

            if (!actius1)
            {
                AssignarGuanyador(idCombat, e2.EntrenadorId);
                return true;
            }

            if (!actius2)
            {
                AssignarGuanyador(idCombat, e1.EntrenadorId);
                return true;
            }

            return false;
        }

        public void AssignarGuanyador(int idCombat, int idEntrenador)
        {
            var combat = _context.Combats.Find(idCombat);
            var guanyador = _context.Entrenadors.Find(idEntrenador);

            combat.Guanyador = guanyador;
            combat.EstatCombat = EstatCombat.FINALITZAT;
            combat.DataFi = DateTime.Now;

            guanyador.Medalles += 1;
            guanyador.DinersPokedollars += 500;

            _context.SaveChanges();
        }

        public void PassarTorn(int idCombat)
        {
            var combat = _context.Combats.Find(idCombat);
            if (combat.Torn == 1)
            {
                combat.Torn = 2;
            }
            else
            {
                combat.Torn = 1;
            }
            _context.SaveChanges();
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
}
