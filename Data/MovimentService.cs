using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoanaActDefPokemon.Data
{
    public class MovimentService
    {
        private PokemonContext _context;

        public MovimentService(PokemonContext ctx)
        {
            _context = ctx;
        }

        public List<Moviment> LlistarMoviments(TipusPokemon t)
        {
            return _context.Moviments
                .Where(m => m.tipusMoviment == t)
                .ToList();
        }

        public double CalcularEfectivitat(TipusPokemon atacant, TipusPokemon defensor)
        {
            return atacant switch
            {
                TipusPokemon.FOC => defensor switch
                {
                    TipusPokemon.PLANTA => 2.0,
                    TipusPokemon.AIGUA => 0.5,
                    // Si el defensor es del mateix tipus que l'atacant o tipus NORMAL
                    _ => 1.0
                },

                TipusPokemon.AIGUA => defensor switch
                {
                    TipusPokemon.FOC => 2.0,
                    TipusPokemon.PLANTA => 0.5,
                    _ => 1.0
                },

                TipusPokemon.PLANTA => defensor switch
                {
                    TipusPokemon.AIGUA => 2.0,
                    TipusPokemon.FOC => 0.5,
                    _ => 1.0
                },

                TipusPokemon.ELECTRIC => defensor switch
                {
                    TipusPokemon.AIGUA => 2.0,
                    TipusPokemon.PLANTA => 0.5,
                    TipusPokemon.ELECTRIC => 0.5,
                    _ => 1.0
                },

                _ => 1.0
            };
        }
    }
}
