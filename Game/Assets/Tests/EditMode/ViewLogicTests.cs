using System.Linq;
using CardGame.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CardGame.Core.Tests
{
    public class ViewLogicTests
    {
        private static Cell C(string name) => Cell.Parse(name);
        private static ContentAsset Asset => AssetDatabase.LoadAssetAtPath<ContentAsset>("Assets/Data/Contenido.asset");

        /// <summary>Cada palabra de daño o defensa lleva su color en todas las descripciones; la energía que paga cartas, no.</summary>
        [Test]
        public void Descripciones_ResaltanDanioYDefensa()
        {
            var catalog = Asset.ToCatalog();
            var texts = catalog.Cards.Values.SelectMany(c => new[] { Texts.Card(c), Texts.CardBrief(c), Details.Card(c, catalog.Rules) })
                .Concat(catalog.Pieces.Values.SelectMany(p => new[] { Texts.Piece(p), Details.Piece(p, catalog.Rules).Substring(Texts.Slot(p.Slot).Length) }))
                .Concat(catalog.Mains.Values.Select(m => Texts.Passive(m, catalog.Rules)))
                .Concat(catalog.Rivals.Select(r => Words.Paint(r.Description)));
            foreach (var text in texts)
            {
                string plain = System.Text.RegularExpressions.Regex.Replace(text, "<color=#[0-9A-F]{6}><b>[^<{}]+</b></color>", "");
                StringAssert.DoesNotContain("<", plain);
                StringAssert.DoesNotContain("{", plain);
                StringAssert.DoesNotMatch("(?i)armadura|escudo|balístic", plain);
                // Sin color solo queda la energía que se gasta o se gana.
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(plain, "(.*)energía(.*)"))
                    Assert.IsTrue(m.Groups[1].Value.Contains("Cuesta ") || m.Groups[2].Value.Contains("por turno"), text);
            }
            StringAssert.Contains(Words.Energy, Texts.Card(catalog.Cards["mina"]));
            StringAssert.Contains(Words.Ballistic, Texts.Card(catalog.Cards["rafaga"]));
            StringAssert.DoesNotContain(Words.Energy, Texts.Piece(catalog.Pieces.Values.First(p => p.Energy > 0)));
        }

        [Test]
        public void Contenido_SeConvierteSinPerderNada()
        {
            var catalog = Asset.ToCatalog();
            Assert.AreEqual(55, catalog.Cards.Count);
            Assert.AreEqual(63, catalog.Pieces.Count);
            Assert.AreEqual(2, catalog.Rules.SalvageBuys);
            Assert.IsNull(catalog.Pieces["orugas"].Attack);
            Assert.IsNull(catalog.Cards["barrera"].Troop);
            Assert.IsNull(catalog.Cards["muralla"].Troop.Attack);
            Assert.AreEqual(3, catalog.Cards["lince"].Troop.Attack.Damage);
            foreach (var loadout in catalog.Rivals.Select(r => r.Loadout).Concat(catalog.StarterLoadouts))
                Assert.IsNull(MatchFactory.Validate(catalog, loadout), loadout.Name);
            foreach (var rival in catalog.Rivals) Assert.AreEqual(rival.Arena, Board.Find(rival.Arena).Id, rival.Name);
        }

        [Test]
        public void Arte_TodoTieneModeloColoresYAnclajes()
        {
            var art = AssetDatabase.LoadAssetAtPath<ArtSet>("Assets/Data/Arte.asset");
            var catalog = Asset.ToCatalog();
            var ids = catalog.Mains.Keys.Concat(catalog.Pieces.Keys)
                .Concat(catalog.Cards.Values.Where(c => c.Troop != null).Select(c => c.Troop.Id))
                .Concat(new[] { "mina", "mesa", "casilla", "deposito" }).Concat(Board.All.SelectMany(b => new[] { ArenaLook.Of(b.Id).WallA, ArenaLook.Of(b.Id).WallB }));
            foreach (var id in ids)
            {
                var model = art.Find(id);
                Assert.IsNotNull(model, id + " no tiene modelo");
                foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                    foreach (var material in renderer.sharedMaterials)
                        Assert.IsNotNull(art.PaintOf(material.name), id + ": falta el color " + material.name);
            }
            foreach (var card in catalog.Cards.Values.Where(c => c.Troop == null && c.Kind != CardKind.Mine))
                Assert.IsNotNull(art.CardOf(card.Id), card.Id + " no tiene ilustración");
            foreach (var id in catalog.Mains.Keys)
                foreach (var part in new[] { "Ancla_Arma", "Ancla_Armadura", "Ancla_Pierna_D", "Ancla_Pierna_I", "Arma_serie", "Torso" })
                    Assert.IsTrue(art.Find(id).GetComponentsInChildren<Transform>().Any(t => t.name == part), id + ": falta " + part);
        }

        [Test]
        public void Arte_LasArmadurasSeRepartenEnElCuerpo()
        {
            var art = AssetDatabase.LoadAssetAtPath<ArtSet>("Assets/Data/Arte.asset");
            var parts = new[] { "Pecho", "Hombro_D", "Hombro_I", "Espalda" };
            foreach (var piece in Asset.ToCatalog().Pieces.Values.Where(p => p.Slot == Slot.Armor))
            {
                var names = art.Find(piece.Id).transform.Cast<Transform>().Select(t => t.name).ToList();
                CollectionAssert.IsSubsetOf(names, parts, piece.Id);
                CollectionAssert.Contains(names, "Pecho", piece.Id);
            }
            // Los que no tienen torso humano dicen dónde va cada parte.
            foreach (var id in new[] { "nautilo", "pirana", "nemea", "orbita", "eco" })
                foreach (var part in parts)
                    Assert.IsTrue(art.Find(id).GetComponentsInChildren<Transform>().Any(t => t.name == "Ancla_" + part), id + ": falta el lugar de " + part);
            var lion = art.Find("nemea").GetComponentsInChildren<Transform>();
            float muzzle = lion.First(t => t.name == "Ancla_Arma").position.y, mane = lion.First(t => t.name == "Cabeza").GetComponent<Renderer>().bounds.max.y;
            Assert.Greater(muzzle, mane + 0.1f, "el arma de Nemea tiene que disparar por encima de la melena");
            var lure = art.Find("pirana").GetComponentsInChildren<Transform>().First(t => t.name == "Ancla_Arma").position;
            Assert.AreEqual(0, lure.x, 0.01f, "el arma de Piraña va en el señuelo, al centro y no junto a una aleta");
            CollectionAssert.IsSubsetOf(new[] { "Bocina_D", "Bocina_I" }, art.Find("eco").GetComponentsInChildren<Transform>().Select(t => t.name).ToList(), "las bocinas de Eco laten");
            var bell = art.Find("eco").GetComponentsInChildren<Transform>(true);
            CollectionAssert.IsSubsetOf(new[] { "Mandibula", "Arma_serie", "Forma2_Runas" }, bell.Select(t => t.name).ToList(), "Eco abre la boca y se enciende");
            Assert.AreEqual("Cabeza", bell.First(t => t.name == "Ancla_Arma").parent.name, "Eco dispara desde la boca");
            Assert.AreEqual(4, bell.Count(t => t.name.StartsWith("Ancla_Pierna")));
            // Azor cambia de cuerpo entero, y cada uno tiene dónde llevar las piezas.
            var falcon = art.Find("azor").GetComponentsInChildren<Transform>(true).ToList();
            foreach (var part in new[] { "Ancla_Arma", "Ancla_Armadura", "Ancla_Pierna_D", "Ancla_Pierna_I", "Arma_serie", "Torso" })
            {
                bool In(string name, string form) => falcon.First(t => t.name == name).GetComponentsInParent<Transform>(true).Any(t => t.name == form);
                Assert.IsTrue(In(part, "Forma1_Avion"), "avión: " + part);
                Assert.IsTrue(In(part + UnitAnimator.SecondBody, "Forma2_Tirador"), "francotirador: " + part);
            }
            float right = falcon.First(t => t.name == "Ancla_Arma").position.x, left = falcon.First(t => t.name == "Ancla_Arma" + UnitAnimator.Twin).position.x;
            Assert.AreEqual(0, right + left, 0.01f, "un arma igual bajo cada ala");
            Assert.Greater(Mathf.Abs(right - left), 0.4f);
            var mast = art.Find("nautilo").GetComponentsInChildren<Transform>();
            Assert.Greater(mast.First(t => t.name == "Ancla_Arma").position.y, mast.First(t => t.name == "Cabeza").position.y, "el arma de Náutilo va en el periscopio");
            Assert.AreEqual(4, art.Find("nemea").GetComponentsInChildren<Transform>().Count(t => t.name.StartsWith("Ancla_Pierna")));
            Assert.AreEqual(6, art.Find("tejedora").GetComponentsInChildren<Transform>().Count(t => t.name.StartsWith("Ancla_Pierna")));
        }

        [Test]
        public void Colores_SeGuardanPorRobotYVuelvenAlOriginal()
        {
            string prefix = LoadoutEditor.SavePrefix;
            LoadoutEditor.SavePrefix = "pruebas.edit.";
            try
            {
                var livery = new Livery("vanta");
                Assert.IsTrue(livery.IsOriginal);
                Assert.AreEqual(Color.gray, livery.Of("Cuerpo", Color.gray));
                livery.Set(Livery.Tertiary, Color.red);
                livery.Save();
                var again = new Livery("vanta");
                Assert.IsNull(again[Livery.Primary], "lo que no se eligió sigue original");
                Assert.AreEqual(Color.red, again.Of("Luz", Color.gray));
                Assert.AreEqual(Color.gray, again.Of("Metal", Color.gray));
                Assert.AreEqual(Color.gray, again.Of("Plasma", Color.gray), "los colores de energía no cambian");
                Assert.IsTrue(new Livery("bastion").IsOriginal, "cada robot tiene los suyos");
                again.Set(Livery.Tertiary, null);
                again.Save();
                Assert.IsFalse(PlayerPrefs.HasKey(Livery.KeyOf("vanta")));
            }
            finally
            {
                PlayerPrefs.DeleteKey(Livery.KeyOf("vanta"));
                LoadoutEditor.SavePrefix = prefix;
            }
        }

        [Test]
        public void Textos_TodasLasCartasYPiezasTienenDescripcion()
        {
            var catalog = Catalog.Default();
            foreach (var card in catalog.Cards.Values)
            {
                Assert.IsNotEmpty(Texts.Card(card), card.Id);
                Assert.Greater(Details.Card(card, catalog.Rules).Length, 80, card.Id);
                StringAssert.DoesNotEndWith("\n", Details.Card(card, catalog.Rules), card.Id);
            }
            foreach (var piece in catalog.Pieces.Values)
            {
                Assert.IsNotEmpty(Texts.Piece(piece), piece.Id);
                Assert.Greater(Details.Piece(piece, catalog.Rules).Length, 80, piece.Id);
            }
        }

        [Test]
        public void Resumen_CuentaElFinalYAconseja()
        {
            var s = new Scenario(at: "D3", rivalAt: "D5");
            s.Rival.Hp = 2;
            var before = s.State;
            var summary = new MatchSummary();
            s.Shoot(0).Resolve();
            summary.Add(before, s.Events);
            Assert.AreEqual(Outcome.Player0Wins, s.State.Outcome);
            Assert.AreEqual("Destruiste a Óxido con tu arma de serie en el turno\u00A05.", summary.Ending(s.State, "Óxido"));
            StringAssert.Contains("Arma de serie", summary.Advice(s.State));
            Assert.AreEqual(1, summary.Sides[0].Fired);
            Assert.AreEqual(0, summary.Sides[0].Missed);

            s = new Scenario(at: "D3", rivalAt: "D5");
            s.Me.Hp = 3;
            before = s.State;
            summary = new MatchSummary();
            s.Play(1, "misil_cazador", Target.Unit(s.Me.Id)).Resolve();
            summary.Add(before, s.Events);
            Assert.AreEqual("Voltaje te destruyó con Misil Cazador en el turno\u00A05.", summary.Ending(s.State, "Voltaje"));
            StringAssert.StartsWith($"El 100% del daño que recibiste fue {Words.Ballistic}. Probá sumar Blindaje Compuesto", summary.Advice(s.State));
            s.State.Players[0].Hangar.Add("blindaje_compuesto");
            StringAssert.Contains("en el hangar", summary.Advice(s.State));
        }

        [Test]
        public void Planificador_QuitarImpulsoAcortaElRecorrido()
        {
            var s = new Scenario();
            s.State.Players[0].Hand.Add("impulso");
            var planner = new Planner(s.State, 0);
            Assert.IsNull(planner.Play(0));
            Assert.IsNull(planner.MoveTo(C("D6")));
            Assert.AreEqual(5, planner.Plan.Path.Count);
            planner.Unplay(0);
            Assert.AreEqual(C("D4"), planner.Destination);
            Assert.IsNull(PlanValidator.Validate(s.State, 0, planner.Plan));
        }

        [Test]
        public void Planificador_ExtiendeElRecorridoCasillaPorCasilla()
        {
            var planner = new Planner(new Scenario().State, 0);
            planner.MoveTo(C("E1"));
            planner.MoveTo(C("E2"));
            planner.MoveTo(C("D2"));
            Assert.AreEqual(3, planner.Plan.Path.Count);
            planner.MoveTo(C("D1"));
            Assert.AreEqual(0, planner.Plan.Path.Count);
        }

        [Test]
        public void Planificador_CambiarDeArmaReiniciaElObjetivo()
        {
            var s = new Scenario();
            s.State.Players[0].Hangar.Add("canon_riel");
            var planner = new Planner(s.State, 0);
            Assert.IsNotNull(planner.Plan.BasicAttack, "arma guiada: apunta sola al rival");
            planner.ToggleBuy("canon_riel");
            Assert.IsNull(planner.Plan.BasicAttack);
            planner.ToggleBuy("canon_riel");
            Assert.IsNotNull(planner.Plan.BasicAttack);
        }

        [Test]
        public void Planificador_PermiteApuntarAUnaMinaRival()
        {
            var s = new Scenario();
            s.State.Mines.Add(new Mine { Owner = 1, Cell = C("D3"), CardId = "mina" });
            var planner = new Planner(s.State, 0);
            Assert.IsNull(planner.TargetFor(planner.Weapon, C("E3")), "casilla vacía");
            Assert.IsNull(planner.SetBasicAttack(planner.TargetFor(planner.Weapon, C("D3")).Value));
            Assert.AreEqual(C("D3"), planner.Area(planner.Weapon, planner.Plan.BasicAttack.Value)[0]);
        }

        [Test]
        public void Armado_RespetaLimitesSeGuardaYVuelveAlOriginal()
        {
            var catalog = Catalog.Default();
            var original = catalog.StarterLoadouts[0];
            string prefix = LoadoutEditor.SavePrefix;
            LoadoutEditor.SavePrefix = "pruebas.edit.";
            try
            {
                var editor = new LoadoutEditor(catalog, original);
                editor.Restore();
                Assert.IsNull(editor.Problem);
                editor.AddCard("muralla");
                Assert.AreEqual(0, editor.Copies("muralla"), "mazo lleno");
                editor.TogglePiece("mortero_nova");
                Assert.IsFalse(editor.HasPiece("mortero_nova"), "hangar lleno");

                editor.RemoveCard("colibri");
                editor.RemoveCard("granada");
                editor.RemoveCard("impulso");
                Assert.IsNotNull(editor.Problem);
                for (int i = 0; i < 3; i++) editor.AddCard("muralla");
                Assert.AreEqual(2, editor.Copies("muralla"), "dos copias como mucho");
                editor.AddCard("faro");
                editor.TogglePiece("orugas");
                editor.TogglePiece("mortero_nova");
                Assert.IsNull(editor.Problem);
                Assert.AreEqual(2, original.Deck.FindAll(id => id == "colibri").Count, "el original no cambia");

                var reopened = new LoadoutEditor(catalog, original);
                Assert.AreEqual(editor.Current.Deck, reopened.Current.Deck);
                Assert.IsTrue(reopened.HasPiece("mortero_nova"));
                Assert.IsFalse(reopened.IsOriginal);
                reopened.Restore();
                Assert.IsTrue(new LoadoutEditor(catalog, original).IsOriginal);
            }
            finally
            {
                UnityEngine.PlayerPrefs.DeleteKey("pruebas.edit.vanta");
                LoadoutEditor.SavePrefix = prefix;
            }
        }

        [Test]
        public void Tutorial_SiguiendoLosPasosSeGanaEnTresTurnos()
        {
            var tutorial = new Tutorial();
            var state = tutorial.Start;
            Assert.LessOrEqual(tutorial.Steps.Count, 12, "tiene que ser breve");
            var damage = new System.Collections.Generic.List<int>();
            for (int turn = 1; turn <= 3; turn++)
            {
                Assert.AreEqual(Outcome.Ongoing, state.Outcome);
                tutorial.Begin(turn);
                var planner = new Planner(state, 0);
                bool threats = false;
                while (!tutorial.Current.Resolves)
                {
                    var step = tutorial.Current;
                    Assert.AreEqual(turn, step.Turn, step.Title);
                    Assert.IsFalse(tutorial.Allows(Tutorial.Act.Resolve), step.Title + " deja saltearse");
                    if (step.Reads) { tutorial.Next(); continue; }
                    if (step.Card != null)
                    {
                        Assert.IsTrue(tutorial.Allows(Tutorial.Act.Card, step.Card));
                        Assert.IsTrue(tutorial.Allows(Tutorial.Act.Cell, step.Cell.Value.ToString()));
                        int index = state.Players[0].Hand.IndexOf(step.Card);
                        Assert.IsNull(planner.Play(index, planner.TargetFor(planner.Card(index), step.Cell.Value).Value), step.Title);
                    }
                    else if (step.Cell.HasValue)
                    {
                        Assert.IsTrue(tutorial.Allows(Tutorial.Act.Cell, step.Cell.Value.ToString()));
                        Assert.IsNull(planner.MoveTo(step.Cell.Value));
                    }
                    else if (step.Element.StartsWith("hangar-"))
                    {
                        Assert.IsTrue(tutorial.Allows(Tutorial.Act.Piece, step.Element.Substring(7)));
                        Assert.IsNull(planner.ToggleBuy(step.Element.Substring(7)));
                    }
                    else threats = tutorial.Allows(Tutorial.Act.Threats);
                    Assert.IsTrue(tutorial.Check(planner, threats), step.Title + " no se completa");
                }
                var rival = Tutorial.RivalPlan(state);
                Assert.IsNull(PlanValidator.Validate(state, 1, rival));
                var result = TurnResolver.Resolve(state, planner.Plan, rival);
                Assert.IsFalse(result.Events.Any(e => e.Type == EventType.AttackMissed), "un ataque falló en el turno " + turn);
                damage.AddRange(result.Events.Where(e => e.Type == EventType.Damaged && e.TargetId == state.MainOf(0).Id).Select(e => e.Amount));
                if (turn == 1) Assert.AreEqual(3, result.Events.Where(e => e.Type == EventType.ScrapGained && e.Player == 0).Sum(e => e.Amount), "la chatarra que anuncia el texto");
                if (turn == 2)
                {
                    planner.Plan.BuyPiece = null;
                    var bare = TurnResolver.Resolve(state, planner.Plan, rival);
                    Assert.AreEqual(3, bare.Events.Single(e => e.Type == EventType.Damaged && e.TargetId == state.MainOf(0).Id).Amount, "sin comprar, el golpe entra entero");
                }
                state = result.State;
            }
            Assert.AreEqual(Outcome.Player0Wins, state.Outcome);
            Assert.AreEqual(1, damage[0], "moverse 3 casillas frena 2");
            Assert.AreEqual(1, damage[1], "la armadura frena 2");
        }

        [Test]
        public void Torneo_DesbloqueaEnOrdenYNoRepitePremios()
        {
            var catalog = Asset.ToCatalog();
            var cup = new Tournament(catalog);
            Assert.AreEqual(31, catalog.Cards.Keys.Count(id => cup.LockedBy(id) == null), "cartas del inicio");
            Assert.AreEqual(54, catalog.Pieces.Keys.Count(id => cup.LockedBy(id) == null), "piezas del inicio");
            foreach (var loadout in catalog.StarterLoadouts)
                foreach (var id in loadout.Deck.Concat(loadout.Hangar)) Assert.IsNull(cup.LockedBy(id), loadout.Name + " usa algo bloqueado: " + id);

            Assert.IsFalse(cup.CanFace(1));
            Assert.IsFalse(cup.Win(1), "salteó un rival");
            Assert.AreEqual("oxido", cup.LockedBy("mina").Id);
            Assert.AreEqual(6, catalog.Rivals.Count);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(4, catalog.Rivals[i].PrizeCards.Count);
                Assert.AreEqual(i < 3 ? 2 : 1, catalog.Rivals[i].PrizePieces.Count);
                Assert.IsFalse(new Livery(catalog.Rivals[i].Loadout.MainId, catalog.Rivals[i].Colors).IsOriginal, "sin colores propios");
                Assert.IsTrue(cup.CanFace(i));
                Assert.IsTrue(cup.Win(i));
                Assert.IsNull(cup.LockedBy(catalog.Rivals[i].PrizeCards[0]));
                Assert.IsFalse(cup.Win(i), "premio repetido");
            }
            Assert.IsTrue(cup.Finished);
            Assert.IsTrue(catalog.Cards.Keys.Concat(catalog.Pieces.Keys).All(id => cup.LockedBy(id) == null));
            Assert.IsTrue(new Tournament(catalog, 99).Finished, "un avance guardado inválido se corrige");
            cup.Reset();
            Assert.IsNotNull(cup.LockedBy("faro"));
        }

        [Test]
        public void Torneo_ElArmadoVaAparteYRespetaLoBloqueado()
        {
            var catalog = Catalog.Default();
            string prefix = LoadoutEditor.SavePrefix;
            LoadoutEditor.SavePrefix = "pruebas.edit.";
            // Una corrida cortada puede haber dejado su armado.
            UnityEngine.PlayerPrefs.DeleteKey("pruebas.edit.torneo.vanta");
            try
            {
                var cup = new Tournament(catalog);
                var editor = new LoadoutEditor(catalog, catalog.StarterLoadouts[0], cup);
                editor.RemoveCard("colibri");
                editor.AddCard("mina");
                editor.TogglePiece("orugas");
                editor.TogglePiece("placa_mixta");
                Assert.AreEqual(0, editor.Copies("mina"));
                Assert.IsFalse(editor.HasPiece("placa_mixta"));
                Assert.IsTrue(new LoadoutEditor(catalog, catalog.StarterLoadouts[0]).IsOriginal, "cambió el modo libre");

                cup.Win(0);
                editor.AddCard("mina");
                editor.TogglePiece("placa_mixta");
                Assert.IsNull(editor.Problem);
                Assert.AreEqual(1, new LoadoutEditor(catalog, catalog.StarterLoadouts[0], cup).Copies("mina"));
                Assert.AreEqual(0, new LoadoutEditor(catalog, catalog.StarterLoadouts[0], new Tournament(catalog)).Copies("mina"), "conserva una carta bloqueada");
            }
            finally
            {
                UnityEngine.PlayerPrefs.DeleteKey("pruebas.edit.torneo.vanta");
                LoadoutEditor.SavePrefix = prefix;
            }
        }

        [Test]
        public void Sonidos_CadaMomentoTieneArchivo()
        {
            var sounds = AssetDatabase.LoadAssetAtPath<SoundSet>("Assets/Data/Sonidos.asset");
            foreach (Cue cue in System.Enum.GetValues(typeof(Cue)))
            {
                var effect = sounds.Of(cue);
                Assert.IsTrue(effect != null && effect.Clips.Count > 0 && effect.Clips.All(clip => clip != null), "sin sonido: " + cue);
                Assert.Greater(effect.Volume, 0, cue.ToString());
            }
            foreach (Track track in System.Enum.GetValues(typeof(Track)))
                if (track != Track.None) Assert.IsNotNull(sounds.Of(track)?.Clip, "sin música: " + track);
        }

        [Test]
        public void CamaraDeAccion_EligeUnGolpeYSoloCambiaElOrden()
        {
            GameEvent E(Phase phase, EventType type, int unit = 0, int target = 0, int amount = 0, string cause = null) =>
                new GameEvent { Phase = phase, Type = type, UnitId = unit, TargetId = target, Amount = amount, Ref = cause };
            var mains = new[] { 1, 2 };
            var events = new System.Collections.Generic.List<GameEvent>
            {
                E(Phase.Move, EventType.Damaged, 0, 1, 9, "mina"),
                E(Phase.Attack, EventType.AttackFired, 1, 2, 0, "a"), E(Phase.Attack, EventType.MineDestroyed, 1, 0, 0, "a"),
                E(Phase.Attack, EventType.AttackFired, 2, 1, 0, "b"), E(Phase.Attack, EventType.AttackMissed, 2, 1, 0, "b"),
                E(Phase.Attack, EventType.Damaged, 2, 3, 8, "c"), E(Phase.Attack, EventType.Damaged, 1, 2, 5, "a"), E(Phase.Attack, EventType.Pushed, 0, 2)
            };
            var best = Highlight.Find(events, mains);
            Assert.AreSame(events[6], best.Hit, "ni la mina ni el golpe a una tropa cuentan");
            var order = best.Arrange(events);
            CollectionAssert.AreEquivalent(events, order);
            CollectionAssert.AreEqual(new[] { events[0], events[3], events[4], events[1], events[2], events[6], events[5], events[7] }, order);

            events[6].Amount = 4;
            Assert.IsNull(Highlight.Find(events, mains), "un golpe común no mueve la cámara");
            events.Add(E(Phase.Close, EventType.Destroyed, 2));
            Assert.AreSame(events[6], Highlight.Find(events, mains).Hit, "el que derriba cuenta aunque sea débil");
            events[8].UnitId = 1;
            var fall = Highlight.Find(events, mains);
            Assert.IsNull(fall.Shot);
            Assert.AreSame(events, fall.Arrange(events), "sin disparo no hay nada que reordenar");
        }

        private static string MissText(Scenario s, MissReason expected)
        {
            s.Resolve();
            var e = s.Events.Single(x => x.Type == EventType.AttackMissed);
            Assert.AreEqual(expected, e.Reason);
            return Texts.Event(e, s.State.Catalog, id => "X", 0);
        }

        [Test]
        public void Fallos_ElRegistroDiceElMotivo()
        {
            StringAssert.Contains("quedó a 6 casillas y alcanza 3", MissText(new Scenario().Shoot(0), MissReason.OutOfRange));
            StringAssert.Contains("obstáculo", MissText(new Scenario(at: "C3", rivalAt: "C5").Shoot(0), MissReason.Obstacle));
            StringAssert.Contains("Señuelo", MissText(new Scenario(at: "D4", rivalAt: "D6").Shoot(0).Play(1, "senuelo"), MissReason.Decoy));
            StringAssert.Contains("Interferencia", MissText(new Scenario(at: "D3", rivalAt: "D6").Shoot(0).Play(1, "interferencia"), MissReason.Interference));
            StringAssert.Contains("donde apuntó", MissText(new Scenario(at: "D3").Play(0, "granada", "D4"), MissReason.Empty));
            StringAssert.Contains("en la línea", MissText(new Scenario(at: "A1").Play(0, "lanza_termica", Target.Toward(Direction.North)), MissReason.Empty));
            StringAssert.Contains("la casilla D6 quedó a 5", MissText(new Scenario().Play(0, "granada", "D6"), MissReason.OutOfRange));
            var mined = new Scenario(at: "D2").Walk(0, "D3").Basic(0, Target.At(C("D3")));
            mined.State.Mines.Add(new Mine { Owner = 1, Cell = C("D3"), CardId = "mina" });
            StringAssert.Contains("la mina ya no estaba", MissText(mined, MissReason.MineGone));
        }

        [Test]
        public void Pronostico_DeTropaCoincideConLoQueHace()
        {
            var s = new Scenario();
            var bird = s.Troop(0, "colibri", "D3");
            var (cell, target) = TroopForecast.Of(s.State, bird);
            s.Resolve();
            Assert.AreEqual(s.Find(bird).Cell, cell);
            Assert.IsTrue(target.IsMain);
        }

        [Test]
        public void Planificador_ForjaEligeDosComprasYLosDemasUna()
        {
            MatchState Match(string main)
            {
                var catalog = Catalog.Default();
                var state = new MatchState(catalog, Board.Default());
                state.AddUnit(0, catalog.Mains[main], null, Cell.Parse("D1"), 0);
                state.AddUnit(1, catalog.Mains["bastion"], null, Cell.Parse("D7"), 0);
                state.Players[0].Scrap = 30;
                state.Players[0].Hangar.AddRange(new[] { "blindaje_compuesto", "escudo_fase", "orugas", "canon_riel" });
                return state;
            }
            string Chosen(Planner p) => string.Join(" ", p.Plan.Purchases());

            var forge = new Planner(Match("forja"), 0);
            Assert.IsNull(forge.ToggleBuy("blindaje_compuesto"));
            Assert.IsNull(forge.ToggleBuy("orugas"));
            Assert.AreEqual("blindaje_compuesto orugas", Chosen(forge));
            Assert.IsNotNull(forge.ToggleBuy("canon_riel"), "ya eligió dos");
            Assert.IsNull(forge.ToggleBuy("escudo_fase"), "la de la misma ranura se reemplaza");
            Assert.AreEqual("orugas escudo_fase", Chosen(forge));
            Assert.IsNull(forge.ToggleBuy("orugas"), "tocarla otra vez la cancela");
            Assert.AreEqual("escudo_fase", Chosen(forge));
            Assert.AreEqual(30 - PlanValidator.NetCost(forge.State, 0, forge.State.Catalog.Pieces["escudo_fase"]), forge.ScrapLeft);
            forge.Own.Scrap = 6;
            Assert.IsNotNull(forge.ToggleBuy("orugas"), "no alcanza para las dos");
            Assert.AreEqual("escudo_fase", Chosen(forge));

            var other = new Planner(Match("vanta"), 0);
            Assert.IsNull(other.ToggleBuy("blindaje_compuesto"));
            Assert.IsNull(other.ToggleBuy("orugas"));
            Assert.AreEqual("orugas", Chosen(other), "elegir otra cambia la compra");
        }
    }
}
