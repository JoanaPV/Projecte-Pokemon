using JoanaActDefPokemon.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JoanaActDefPokemon
{
class Program
    {
        static void Main(string[] args)
        {
            using (var ctx = new PokemonContext())
            {
                // CREACIÓN DE ENTIDADES
                // ENTRENADORS
                var rojo = new Entrenador() { Nom = "Rojo", Cognoms = "Rojizo", Medalles = 1, DinersPokedollars = 1500 };
                var azul = new Entrenador() { Nom = "Azul", Cognoms = "Azulejo", Medalles = 2, DinersPokedollars = 1500 };
                var verde = new Entrenador() { Nom = "Verde", Cognoms = "Verdosa", Medalles = 1, DinersPokedollars = 1500 };
                var ash = new Entrenador() { Nom = "Ash", Cognoms = "Ketchum", Medalles = 2, DinersPokedollars = 1500 };

                // POKÉMONS
                var cleffa = new Pokemon() { Nom = "Cleffa", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = verde };
                var gastly = new Pokemon() { Nom = "Gastly", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = verde };
                var khangastan = new Pokemon() { Nom = "Khangaskan", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = verde };
                var bellsprout = new Pokemon() { Nom = "Bellsprout", Tipus = TipusPokemon.PLANTA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = verde };
                var vulpix = new Pokemon() { Nom = "Vulpix", Tipus = TipusPokemon.FOC, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = verde };
                var horsea = new Pokemon() { Nom = "Horsea", Tipus = TipusPokemon.AIGUA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = verde };
                var heracros = new Pokemon() { Nom = "Heracros", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = ash };
                var chikorita = new Pokemon() { Nom = "Chikorita", Tipus = TipusPokemon.PLANTA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = ash };
                var cyndaquil = new Pokemon() { Nom = "Cyndaquil", Tipus = TipusPokemon.FOC, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = ash };
                var totodile = new Pokemon() { Nom = "Totodile", Tipus = TipusPokemon.AIGUA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = ash };
                var hothoot = new Pokemon() { Nom = "Hoothoot", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = ash };
                var phanpy = new Pokemon() { Nom = "Phanpy", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = ash };
                var pikachu = new Pokemon() { Nom = "Pikachu", Tipus = TipusPokemon.ELECTRIC, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = rojo };
                var lapras = new Pokemon() { Nom = "Lapras", Tipus = TipusPokemon.AIGUA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = rojo };
                var snorlax = new Pokemon() { Nom = "Snorlax", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = rojo };
                var charmander = new Pokemon() { Nom = "Charmander", Tipus = TipusPokemon.FOC, Nivell = 5, PuntsVida = 50, nivellEvolucio = 16, PuntsVidaMaxims = 50, entrenador = rojo };
                var charmeleon = new Pokemon() { Nom = "Charmeleon", Tipus = TipusPokemon.FOC, Nivell = 16, PuntsVida = 100, nivellEvolucio = 36, PuntsVidaMaxims = 100 };
                var charizard = new Pokemon() { Nom = "Charizard", Tipus = TipusPokemon.FOC, Nivell = 36, PuntsVida = 150, PuntsVidaMaxims = 150 };
                var squirtle = new Pokemon() { Nom = "Squirtle", Tipus = TipusPokemon.AIGUA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = rojo };
                var wartortle = new Pokemon() { Nom = "Wartortle", Tipus = TipusPokemon.AIGUA, Nivell = 16, PuntsVida = 100, nivellEvolucio = 36, PuntsVidaMaxims = 100 };
                var blastoise = new Pokemon() { Nom = "Blastoise", Tipus = TipusPokemon.AIGUA, Nivell = 36, PuntsVida = 150, PuntsVidaMaxims = 150 };
                var bulbasaur = new Pokemon() { Nom = "Bulbasaur", Tipus = TipusPokemon.PLANTA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = rojo };
                var ivysaur = new Pokemon() { Nom = "Ivysaur", Tipus = TipusPokemon.PLANTA, Nivell = 16, PuntsVida = 100, nivellEvolucio = 36, PuntsVidaMaxims = 100 };
                var venusaur = new Pokemon() { Nom = "Venusaur", Tipus = TipusPokemon.PLANTA, Nivell = 36, PuntsVida = 150, PuntsVidaMaxims = 150 };
                var growlithe = new Pokemon() { Nom = "Growlithe", Tipus = TipusPokemon.FOC, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = azul };
                var exeggcute = new Pokemon() { Nom = "Exeggcute", Tipus = TipusPokemon.PLANTA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = azul };
                var rhyhorn = new Pokemon() { Nom = "Rhyhorn", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = azul };
                var magikarp = new Pokemon() { Nom = "Magikarp", Tipus = TipusPokemon.AIGUA, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = azul };
                var machop = new Pokemon() { Nom = "Machop", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = azul };
                var pidgey = new Pokemon() { Nom = "Pidgey", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50, entrenador = azul };
                var eevee = new Pokemon() { Nom = "Eevee", Tipus = TipusPokemon.NORMAL, Nivell = 5, PuntsVida = 50, PuntsVidaMaxims = 50 };
                // MOVIMIENTS
                var impactrueno = new Moviment() { nom = "Impactrueno", tipusMoviment = TipusPokemon.ELECTRIC, potencia = 40, precisio = 100 };
                var lanzallamas = new Moviment() { nom = "Lanzallamas", tipusMoviment = TipusPokemon.FOC, potencia = 90, precisio = 100 };
                var hidrobomba = new Moviment() { nom = "Hidrobomba", tipusMoviment = TipusPokemon.AIGUA, potencia = 110, precisio = 80 };
                var latigo = new Moviment() { nom = "Latigazo Cepa", tipusMoviment = TipusPokemon.PLANTA, potencia = 45, precisio = 100 };
                var placaje = new Moviment() { nom = "Placaje", tipusMoviment = TipusPokemon.NORMAL, potencia = 35, precisio = 95 };
                var bolavoltio = new Moviment() { nom = "Bola Voltio", tipusMoviment = TipusPokemon.ELECTRIC, potencia = 60, precisio = 100 };
                var ascuas = new Moviment() { nom = "Ascuas", tipusMoviment = TipusPokemon.FOC, potencia = 40, precisio = 100 };
                var pistolaAgua = new Moviment() { nom = "Pistola Agua", tipusMoviment = TipusPokemon.AIGUA, potencia = 40, precisio = 100 };
                var hojaAfilada = new Moviment() { nom = "Hoja Afilada", tipusMoviment = TipusPokemon.PLANTA, potencia = 55, precisio = 95 };
                var golpeCuerpo = new Moviment() { nom = "Golpe Cuerpo", tipusMoviment = TipusPokemon.NORMAL, potencia = 50, precisio = 100 };
                var placajeElectrico = new Moviment() { nom = "Placaje Eléctrico", tipusMoviment = TipusPokemon.ELECTRIC, potencia = 50, precisio = 95 };
                var llamarada = new Moviment() { nom = "Llamarada", tipusMoviment = TipusPokemon.FOC, potencia = 120, precisio = 85 };
                var surf = new Moviment() { nom = "Surf", tipusMoviment = TipusPokemon.AIGUA, potencia = 90, precisio = 100 };
                var hojaMagica = new Moviment() { nom = "Hoja Mágica", tipusMoviment = TipusPokemon.PLANTA, potencia = 70, precisio = 100 };
                var ataqueRapido = new Moviment() { nom = "Ataque Rápido", tipusMoviment = TipusPokemon.NORMAL, potencia = 40, precisio = 100 };
                var chispazo = new Moviment() { nom = "Chispazo", tipusMoviment = TipusPokemon.ELECTRIC, potencia = 70, precisio = 90 };
                var giroFuego = new Moviment() { nom = "Giro Fuego", tipusMoviment = TipusPokemon.FOC, potencia = 60, precisio = 100 };
                var aquaJet = new Moviment() { nom = "Aqua Jet", tipusMoviment = TipusPokemon.AIGUA, potencia = 40, precisio = 100 };
                var gigaDrenado = new Moviment() { nom = "Gigadrenado", tipusMoviment = TipusPokemon.PLANTA, potencia = 75, precisio = 100 };
                var ataqueFuria = new Moviment() { nom = "Ataque Furia", tipusMoviment = TipusPokemon.NORMAL, potencia = 15, precisio = 85 };



                charmander.evolucioSeguent.Add(charmeleon);
                charmeleon.evolucioPrevia.Add(charmander);
                charmeleon.evolucioSeguent.Add(charizard);
                charizard.evolucioPrevia.Add(charmeleon);
                squirtle.evolucioSeguent.Add(wartortle);
                wartortle.evolucioPrevia.Add(squirtle);
                wartortle.evolucioSeguent.Add(blastoise);
                blastoise.evolucioPrevia.Add(wartortle);
                bulbasaur.evolucioSeguent.Add(ivysaur);
                ivysaur.evolucioPrevia.Add(bulbasaur);
                ivysaur.evolucioSeguent.Add(venusaur);

                // AÑADIR TRATAMIENTOS A PELUQUEROS
                rojo.pokemons.Add(pikachu);
                rojo.pokemons.Add(charmander);
                rojo.pokemons.Add(squirtle);
                rojo.pokemons.Add(bulbasaur);
                rojo.pokemons.Add(lapras);

                azul.pokemons.Add(growlithe);
                azul.pokemons.Add(exeggcute);
                azul.pokemons.Add(rhyhorn);
                azul.pokemons.Add(magikarp);
                azul.pokemons.Add(machop);
                azul.pokemons.Add(pidgey);

                verde.pokemons.Add(cleffa);
                verde.pokemons.Add(gastly);
                verde.pokemons.Add(khangastan);
                verde.pokemons.Add(bellsprout);
                verde.pokemons.Add(vulpix);
                verde.pokemons.Add(horsea);

                ash.pokemons.Add(heracros);
                ash.pokemons.Add(chikorita);
                ash.pokemons.Add(cyndaquil);
                ash.pokemons.Add(totodile);
                ash.pokemons.Add(hothoot);
                ash.pokemons.Add(phanpy);


                // PERSISTENCIA
                ctx.Moviments.Add(impactrueno);
                ctx.Moviments.Add(lanzallamas);
                ctx.Moviments.Add(hidrobomba);
                ctx.Moviments.Add(latigo);
                ctx.Moviments.Add(placaje);
                ctx.Moviments.Add(bolavoltio);
                ctx.Moviments.Add(ascuas);
                ctx.Moviments.Add(pistolaAgua);
                ctx.Moviments.Add(hojaAfilada);
                ctx.Moviments.Add(golpeCuerpo);
                ctx.Moviments.Add(placajeElectrico);
                ctx.Moviments.Add(llamarada);
                ctx.Moviments.Add(surf);
                ctx.Moviments.Add(hojaMagica);
                ctx.Moviments.Add(ataqueRapido);
                ctx.Moviments.Add(chispazo);
                ctx.Moviments.Add(giroFuego);
                ctx.Moviments.Add(aquaJet);
                ctx.Moviments.Add(gigaDrenado);
                ctx.Moviments.Add(ataqueFuria);
                ctx.Pokemons.Add(pikachu);
                ctx.Pokemons.Add(eevee);
                ctx.Pokemons.Add(charmeleon);
                ctx.Pokemons.Add(charizard);
                ctx.Pokemons.Add(wartortle);
                ctx.Pokemons.Add(blastoise);
                ctx.Pokemons.Add(ivysaur);
                ctx.Pokemons.Add(venusaur);
                ctx.Pokemons.Add(charmander);
                ctx.Pokemons.Add(squirtle);
                ctx.Pokemons.Add(bulbasaur);
                ctx.Pokemons.Add(lapras);
                ctx.Pokemons.Add(pidgey);
                ctx.Pokemons.Add(machop);
                ctx.Pokemons.Add(magikarp);
                ctx.Pokemons.Add(rhyhorn);
                ctx.Pokemons.Add(exeggcute);
                ctx.Pokemons.Add(growlithe);
                ctx.Pokemons.Add(cleffa);
                ctx.Pokemons.Add(gastly);
                ctx.Pokemons.Add(khangastan);
                ctx.Pokemons.Add(bellsprout);
                ctx.Pokemons.Add(vulpix);
                ctx.Pokemons.Add(horsea);
                ctx.Pokemons.Add(heracros);
                ctx.Pokemons.Add(chikorita);
                ctx.Pokemons.Add(cyndaquil);
                ctx.Pokemons.Add(totodile);
                ctx.Pokemons.Add(hothoot);
                ctx.Pokemons.Add(phanpy);
                ctx.Entrenadors.Add(rojo);
                ctx.Entrenadors.Add(verde);
                ctx.Entrenadors.Add(ash);
                ctx.Entrenadors.Add(azul);
                ctx.SaveChanges();

                Console.WriteLine("\n*** DATOS INSERTADOS ***");
                // LECTURA
                PokemonService ps = new PokemonService(ctx);
                EntrenadorService es = new EntrenadorService(ctx);
                MovimentService ms = new MovimentService(ctx);
                CombatService cs = new CombatService(ctx);

                List<Entrenador> listaEntrenadores = es.llistarEntrenadors();
                List<Pokemon> pokemonsEnt = new List<Pokemon>();
                foreach (Entrenador e in listaEntrenadores)
                {
                    Console.WriteLine("\n*** ENTRENADOR ***");
                    Console.WriteLine(e.ToString());
                    pokemonsEnt = ps.EquipActiu(e.EntrenadorId);
                    Console.WriteLine("\n*** EQUIP DE POKÉMONS ***");
                    foreach (Pokemon p in pokemonsEnt)
                    {
                        Console.WriteLine(p.ToString());
                    }
                }
                Console.WriteLine("\n*** AFEGIR NOU POKEMON A L'ENTRENADOR: ***");
                Console.WriteLine(rojo.ToString());
                Console.WriteLine("\n*** NUMERO POKEMONS A L'EQUIP: ***");
                Console.WriteLine(rojo.pokemons.Count());
                Console.WriteLine("\n*** POKEMON NOU A AFEGIR: ***");
                Console.WriteLine(snorlax.ToString());
                bool afegit = es.AddPokemon(rojo.EntrenadorId, snorlax);
                Console.WriteLine("\n*** S'HA AFEGIT CORRECTAMENT? ***");
                Console.WriteLine(afegit);
                Console.WriteLine("\n*** AFEGIR NOU POKEMON A L'ENTRENADOR: ***");
                Console.WriteLine(azul.ToString());
                Console.WriteLine("\n*** NUMERO POKEMONS A L'EQUIP: ***");
                Console.WriteLine(azul.pokemons.Count());
                Console.WriteLine("\n*** POKEMON NOU A AFEGIR: ***");
                Console.WriteLine(eevee.ToString());
                bool afegit2 = es.AddPokemon(azul.EntrenadorId, eevee);
                Console.WriteLine("\n*** S'HA AFEGIT CORRECTAMENT? ***");
                Console.WriteLine(afegit2);
                int idPikachu = pikachu.PokemonId;
                Console.WriteLine("\n*** Pikachu guanya 250 EXP ***");
                ps.GuanyarExperiencia(idPikachu, 250);
                Pokemon p1 = ps.retornarUnPokemon(idPikachu);
                Console.WriteLine(p1.ToString());
                Console.WriteLine("\n*** Pikachu rep 70 dany ***");
                ps.RebreDany(idPikachu, 70);
                p1 = ps.retornarUnPokemon(idPikachu);
                Console.WriteLine(p1.ToString());
                Console.WriteLine("\n*** Equip actiu de Rojo ***");
                ICollection<Pokemon> equipActiu = ps.EquipActiu(rojo.EntrenadorId);

                foreach (Pokemon p in equipActiu)
                {
                    Console.WriteLine(p.ToString());
                }
                Console.WriteLine("\n*** Curant Pikachu ***");
                ps.Curar(idPikachu);
                p1 = ps.retornarUnPokemon(idPikachu);
                Console.WriteLine(p1.ToString());
                Console.WriteLine("\n*** Equip actiu de Rojo DESPRÉS DE CURAR ***");
                equipActiu = ps.EquipActiu(rojo.EntrenadorId);

                foreach (Pokemon p in equipActiu)
                {
                    Console.WriteLine(p.ToString());
                }
                Console.WriteLine("\n*** CADENA EVOLUTIVA DE FOC: ***");
                List<Pokemon> cadena = ps.CadenaEvolutiva(charmander.PokemonId);
                foreach (Pokemon p in cadena)
                {
                    Console.WriteLine(p.ToString());
                }

                Console.WriteLine("\n*** CADENA EVOLUTIVA DE AIGUA: ***");
                cadena = ps.CadenaEvolutiva(squirtle.PokemonId);
                foreach (Pokemon p in cadena)
                {
                    Console.WriteLine(p.ToString());
                }

                Console.WriteLine("\n*** CADENA EVOLUTIVA DE PLANTA: ***");
                cadena = ps.CadenaEvolutiva(bulbasaur.PokemonId);
                foreach (Pokemon p in cadena)
                {
                    Console.WriteLine(p.ToString());
                }

                Console.WriteLine("\n*** SENSE CADENA EVOLUTIVA: ***");
                cadena = ps.CadenaEvolutiva(pikachu.PokemonId);
                foreach (Pokemon p in cadena)
                {
                    Console.WriteLine(p.ToString());
                }
                cadena = ps.CadenaEvolutiva(eevee.PokemonId);
                foreach (Pokemon p in cadena)
                {
                    Console.WriteLine(p.ToString());
                }

                List<Pokemon> llistatPokemons = ps.LlistarPokemons();

                foreach (Pokemon p in llistatPokemons)
                {
                    List<Moviment> llistatMoviments = ms.LlistarMoviments(p.Tipus);

                    foreach (Moviment m in llistatMoviments)
                    {
                        Console.WriteLine("\n");
                        ps.AprendreMoviment(p.PokemonId, m.MovimentId);

                    }

                    List<Moviment> movPokemon = ps.LlistarMovimentsDisponibles(p.PokemonId);
                    Console.WriteLine($"\n*** MOVIMENTS DE {p.Nom} ***");

                    foreach (Moviment m in movPokemon)
                    {
                        Console.WriteLine(m.ToString());
                    }
                }

                int idRojo = rojo.EntrenadorId;
                int idAsh = ash.EntrenadorId;
                var combat = cs.IniciarCombat(idRojo, idAsh);
                Console.WriteLine("\n");
                Console.WriteLine("\n*** COMBAT CREAT ***");
                Console.WriteLine($"\n¡Combat iniciat entre {rojo.Nom} i {ash.Nom}!");

                while (!cs.ComprovarFiCombat(combat.IdCombat))
                {
                    int atacantId, defensorId;
                    Pokemon atacant, defensor;
                    int idMoviment;

                    if (combat.Torn == 1)
                    {
                        atacant = cs.PokemonActiu(idRojo, combat.IdCombat);
                        defensor = cs.PokemonActiu(idAsh, combat.IdCombat);
                    }
                    else
                    {
                        atacant = cs.PokemonActiu(idAsh, combat.IdCombat);
                        defensor = cs.PokemonActiu(idRojo, combat.IdCombat);
                    }

                    var moviments = ps.LlistarMovimentsDisponibles(atacant.PokemonId);
                    var rnd = new Random();
                    idMoviment = moviments[rnd.Next(moviments.Count)].MovimentId;

                    string resultat = cs.UsarMoviment(combat.IdCombat, atacant.PokemonId, defensor.PokemonId, idMoviment);
                    Console.WriteLine(resultat);

                    cs.PassarTorn(combat.IdCombat);
                }

                Entrenador guanyador = ctx.Combats.Find(combat.IdCombat).Guanyador;
                Console.WriteLine($"\nEl combat ha finalitzat! Guanyador: {guanyador.Nom} amb {guanyador.Medalles} medalles i {guanyador.DinersPokedollars} Pokedollars.");

                Console.WriteLine("\n*** LLISTAR MOVIMENTS DISPONIBLES DE PIKACHU ***");
                List<Moviment> movimentsPikachu = ps.LlistarMovimentsDisponibles(pikachu.PokemonId);
                foreach (Moviment m in movimentsPikachu)
                {
                    Console.WriteLine(m.ToString());
                }
                Console.WriteLine($"\n*** OBLIDAR UN MOVIMENT {pikachu.Nom} ***");
                ps.OblidarMoviment(pikachu.PokemonId, movimentsPikachu[0].MovimentId);
                movimentsPikachu = ps.LlistarMovimentsDisponibles(pikachu.PokemonId);
                Console.WriteLine($"\n*** MOVIMENTS DE {pikachu.Nom} DESPRÉS D'OBLIDAR UN MOVIMENT ***");
                foreach (Moviment m in movimentsPikachu)
                {
                    Console.WriteLine(m.ToString());
                }
            }
        }
    }
}

