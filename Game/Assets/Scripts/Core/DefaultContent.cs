namespace CardGame.Core
{
    /// <summary>Contenido de la primera versión. Fuente: docs/cartas.md y docs/personajes.md.</summary>
    public sealed partial class Catalog
    {
        public static Catalog Default()
        {
            var c = new Catalog { StockWeapon = Attack(3, DamageType.Ballistic, Aim.Guided, 3) };

            c.Add(new MainDef { Id = "vanta", Name = "Vanta", Hp = 30, Move = 3, Passive = Passive.Trail });
            c.Add(new MainDef { Id = "bastion", Name = "Bastión", Hp = 36, Move = 2, Passive = Passive.Anchor });
            c.Add(new MainDef { Id = "aguja", Name = "Aguja", Hp = 32, Move = 2, Passive = Passive.Sight });
            c.Add(new MainDef { Id = "ariete", Name = "Ariete", Hp = 33, Move = 2, Passive = Passive.Ram });
            c.Add(new MainDef { Id = "colmena", Name = "Colmena", Hp = 34, Move = 2, Passive = Passive.Swarm });
            c.Add(new MainDef { Id = "forja", Name = "Forja", Hp = 32, Move = 2, Passive = Passive.Salvage });
            c.Add(new MainDef { Id = "jano", Name = "Jano", Hp = 27, Move = 2, Passive = Passive.Duality });
            c.Add(new MainDef { Id = "azor", Name = "Azor", Hp = 28, Move = 3, Passive = Passive.Flight });
            c.Add(new MainDef { Id = "nautilo", Name = "Náutilo", Hp = 28, Move = 2, Passive = Passive.Dive });
            c.Add(new MainDef { Id = "parca", Name = "Parca", Hp = 29, Move = 2, Passive = Passive.Reap });
            c.Add(new MainDef { Id = "pirana", Name = "Piraña", Hp = 33, Move = 3, Passive = Passive.Bite });
            c.Add(new MainDef { Id = "brasa", Name = "Brasa", Hp = 25, Move = 2, Passive = Passive.Rebirth });
            c.Add(new MainDef { Id = "nemea", Name = "Nemea", Hp = 35, Move = 3, Passive = Passive.Pounce });
            c.Add(new MainDef { Id = "tejedora", Name = "Tejedora", Hp = 39, Move = 2, Passive = Passive.Web });
            c.Add(new MainDef { Id = "orbita", Name = "Órbita", Hp = 38, Move = 2, Passive = Passive.Gravity });
            c.Add(new MainDef { Id = "eco", Name = "Eco", Hp = 32, Move = 2, Passive = Passive.Echo });

            var rail = Attack(5, DamageType.Ballistic, Aim.Line, 5);
            rail.Penetration = 2;
            var nova = Attack(4, DamageType.Ballistic, Aim.Cross, 4);
            nova.IgnoresObstacles = true;
            c.Add(new PieceDef { Id = "canon_riel", Name = "Cañón Riel", Slot = Slot.Weapon, Cost = 6, Attack = rail });
            c.Add(new PieceDef { Id = "enjambre_plasma", Name = "Enjambre de Plasma", Slot = Slot.Weapon, Cost = 5, Attack = Attack(4, DamageType.Energy, Aim.Guided, 4) });
            c.Add(new PieceDef { Id = "mortero_nova", Name = "Mortero Nova", Slot = Slot.Weapon, Cost = 6, Attack = nova });
            c.Add(new PieceDef { Id = "blindaje_compuesto", Name = "Blindaje Compuesto", Slot = Slot.Armor, Cost = 5, Armor = 2 });
            c.Add(new PieceDef { Id = "escudo_fase", Name = "Escudo de Fase", Slot = Slot.Armor, Cost = 5, Shield = 2 });
            c.Add(new PieceDef { Id = "placa_mixta", Name = "Placa Mixta", Slot = Slot.Armor, Cost = 6, Armor = 1, Shield = 1, Repair = 1 });
            c.Add(new PieceDef { Id = "propulsores", Name = "Propulsores", Slot = Slot.Legs, Cost = 4, Move = 1 });
            c.Add(new PieceDef { Id = "orugas", Name = "Orugas", Slot = Slot.Legs, Cost = 4, Armor = 1, Steady = true });
            c.Add(new PieceDef { Id = "saltadoras", Name = "Saltadoras", Slot = Slot.Legs, Cost = 5, Leaps = true });

            c.AddTroop(2, new TroopDef { Id = "colibri", Name = "Colibrí", Hp = 4, Move = 2, Behaviour = TroopBehaviour.HuntNearest, Attack = Attack(2, DamageType.Ballistic, Aim.Guided, 2) });
            c.AddTroop(4, new TroopDef { Id = "lince", Name = "Lince", Hp = 7, Move = 1, Behaviour = TroopBehaviour.HuntMain, Attack = Attack(3, DamageType.Energy, Aim.Guided, 3) });
            c.AddTroop(3, new TroopDef { Id = "muralla", Name = "Muralla", Hp = 12, Armor = 1, Behaviour = TroopBehaviour.Hold });
            c.AddTroop(3, new TroopDef { Id = "chatarrero", Name = "Chatarrero", Hp = 5, Move = 2, Behaviour = TroopBehaviour.SeekDepot });
            c.AddTroop(3, new TroopDef { Id = "nodriza", Name = "Nodriza", Hp = 5, Move = 2, Behaviour = TroopBehaviour.FollowMain, Repair = 2 });
            c.AddTroop(3, new TroopDef { Id = "faro", Name = "Faro", Hp = 4, Behaviour = TroopBehaviour.Hold, AuraDamage = 1, AuraRange = 2 });

            var turret = Attack(3, DamageType.Ballistic, Aim.Guided, 4);
            turret.IgnoresObstacles = true;
            c.AddTroop(3, new TroopDef { Id = "torreta", Name = "Torreta", Hp = 3, Behaviour = TroopBehaviour.HuntMain, Attack = turret });

            var piston = Attack(5, DamageType.Ballistic, Aim.Guided, 1);
            piston.Push = 1;
            c.AddAttack("rafaga", "Ráfaga", 1, Attack(3, DamageType.Ballistic, Aim.Guided, 3));
            c.Add(new CardDef { Id = "mina", Name = "Mina", Kind = CardKind.Mine, Energy = 1, Attack = Attack(4, DamageType.Energy, Aim.Cell, 0) });
            c.AddAttack("granada", "Granada", 2, Attack(4, DamageType.Ballistic, Aim.Cross, 3));
            c.AddAttack("golpe_piston", "Golpe de Pistón", 2, piston);
            c.AddAttack("misil_cazador", "Misil Cazador", 3, Attack(5, DamageType.Ballistic, Aim.Guided, 5));
            c.AddAttack("lanza_termica", "Lanza Térmica", 3, Attack(6, DamageType.Energy, Aim.Line, 4));
            c.AddAttack("sobrecarga", "Sobrecarga", 5, Attack(9, DamageType.Energy, Aim.Cell, 3));

            c.AddSupport("impulso", "Impulso", 1, SupportEffect.Move, 2);
            c.AddSupport("placas_emergencia", "Placas de Emergencia", 2, SupportEffect.Armor, 3);
            c.AddSupport("barrera", "Barrera", 2, SupportEffect.Shield, 3);
            c.AddSupport("senuelo", "Señuelo", 2, SupportEffect.Decoy, 1);
            c.AddSupport("reparacion", "Reparación", 3, SupportEffect.Repair, 6);
            c.AddSupport("municion_perforante", "Munición Perforante", 2, SupportEffect.Penetration, 2);
            c.AddSupport("sobremarcha", "Sobremarcha", 2, SupportEffect.Overdrive, 2, turns: 2);
            c.AddSupport("modulo_combate", "Módulo de Combate", 2, SupportEffect.TroopModule, 3);
            c.AddSupport("corrosion", "Corrosión", 2, SupportEffect.Corrosion, 2, range: 3, turns: 2);
            c.AddSupport("interferencia", "Interferencia", 2, SupportEffect.Interference, 2);
            c.AddSupport("pulso_emp", "Pulso EMP", 3, SupportEffect.Emp, 2, range: 3);
            c.AddReinforcements();
            c.AddArsenal();
            c.AddOutfits();
            c.GradePieces();
            c.MatchPieces();
            c.AddLoadouts();
            return c;
        }

        /// <summary>Segunda tanda: 20 cartas y 10 tropas.</summary>
        private void AddReinforcements()
        {
            AddTroop(1, new TroopDef { Id = "avispa", Name = "Avispa", Hp = 2, Move = 3, Behaviour = TroopBehaviour.HuntNearest, Attack = Attack(1, DamageType.Energy, Aim.Guided, 2) });
            AddTroop(3, new TroopDef { Id = "mastin", Name = "Mastín", Hp = 7, Move = 2, Behaviour = TroopBehaviour.HuntMain, Attack = Attack(4, DamageType.Ballistic, Aim.Guided, 1) });
            AddTroop(4, new TroopDef { Id = "halcon", Name = "Halcón", Hp = 4, Move = 1, Behaviour = TroopBehaviour.HuntMain, Attack = Attack(3, DamageType.Ballistic, Aim.Guided, 5) });
            AddTroop(6, new TroopDef { Id = "coloso", Name = "Coloso", Hp = 14, Move = 1, Armor = 1, Behaviour = TroopBehaviour.HuntNearest, Attack = Attack(5, DamageType.Ballistic, Aim.Guided, 2) });
            AddTroop(3, new TroopDef { Id = "escudero", Name = "Escudero", Hp = 8, Move = 2, Behaviour = TroopBehaviour.FollowMain, AuraArmor = 1, AuraShield = 1, AuraRange = 1 });
            AddTroop(3, new TroopDef { Id = "domo", Name = "Domo", Hp = 6, Behaviour = TroopBehaviour.Hold, AuraShield = 2, AuraRange = 2 });
            AddTroop(2, new TroopDef { Id = "detonador", Name = "Detonador", Hp = 3, Move = 3, Behaviour = TroopBehaviour.HuntNearest, Attack = Attack(5, DamageType.Energy, Aim.Cross, 1), Explodes = true });
            AddTroop(3, new TroopDef { Id = "tesla", Name = "Tesla", Hp = 5, Behaviour = TroopBehaviour.Hold, Attack = Attack(2, DamageType.Energy, Aim.Guided, 2), HitsAll = true });
            AddTroop(4, new TroopDef { Id = "saqueador", Name = "Saqueador", Hp = 6, Move = 2, Behaviour = TroopBehaviour.SeekDepot, Attack = Attack(2, DamageType.Ballistic, Aim.Guided, 2) });
            AddTroop(2, new TroopDef { Id = "generador", Name = "Generador", Hp = 7, Behaviour = TroopBehaviour.Hold, Energy = 1 });

            AddAttack("aguijon", "Aguijón", 1, Attack(2, DamageType.Ballistic, Aim.Guided, 5));
            var harpoon = Attack(3, DamageType.Ballistic, Aim.Guided, 4);
            harpoon.Pull = 2;
            AddAttack("arpon", "Arpón", 2, harpoon);
            var dart = Attack(3, DamageType.Ballistic, Aim.Guided, 4);
            dart.Penetration = 3;
            AddAttack("dardo_tungsteno", "Dardo Tungsteno", 2, dart);
            AddAttack("cuchilla_plasma", "Cuchilla de Plasma", 2, Attack(6, DamageType.Energy, Aim.Guided, 1));
            AddAttack("granada_ionica", "Granada Iónica", 2, Attack(4, DamageType.Energy, Aim.Cross, 3));
            var siphon = Attack(4, DamageType.Energy, Aim.Guided, 3);
            siphon.Drain = 2;
            AddAttack("sifon", "Sifón", 3, siphon);
            var finisher = Attack(4, DamageType.Ballistic, Aim.Guided, 3);
            finisher.Finisher = 4;
            AddAttack("golpe_gracia", "Golpe de Gracia", 3, finisher);
            var drill = Attack(6, DamageType.Energy, Aim.Line, 6);
            drill.IgnoresObstacles = true;
            AddAttack("rayo_perforador", "Rayo Perforador", 4, drill);
            var barrage = Attack(6, DamageType.Ballistic, Aim.Cross, 5);
            barrage.IgnoresObstacles = true;
            AddAttack("bombardeo", "Bombardeo", 4, barrage);
            Add(new CardDef { Id = "mina_pesada", Name = "Mina Pesada", Kind = CardKind.Mine, Energy = 2, Attack = Attack(7, DamageType.Ballistic, Aim.Cell, 0) });
            var snare = Attack(2, DamageType.Ballistic, Aim.Cell, 0);
            snare.Stops = true;
            Add(new CardDef { Id = "cepo", Name = "Cepo", Kind = CardKind.Mine, Energy = 1, Attack = snare });

            AddSupport("fortificar", "Fortificar", 3, SupportEffect.Fortify, 3);
            AddSupport("estabilizadores", "Estabilizadores", 1, SupportEffect.Stabilize, 1);
            AddSupport("espinas", "Espinas", 2, SupportEffect.Thorns, 2);
            AddSupport("reparacion_campo", "Reparo Grupal", 2, SupportEffect.FieldRepair, 3);
            AddSupport("regeneracion", "Regeneración", 2, SupportEffect.Regen, 1, turns: 4);
            AddSupport("reciclaje", "Reciclaje", 1, SupportEffect.Recycle, 3);
            AddSupport("suministros", "Suministros", 2, SupportEffect.Supplies, 2);
            AddSupport("orden_ataque", "Orden de Ataque", 2, SupportEffect.Rally, 2);
            AddSupport("sabotaje", "Sabotaje", 2, SupportEffect.Sabotage, 3);
        }

        /// <summary>Categoría y mejora de cada pieza.</summary>
        private void GradePieces()
        {
            foreach (var piece in Pieces.Values)
            {
                piece.Tier = piece.Cost >= 8 ? Tier.Elite : piece.Cost >= 6 || piece.Leaps || !string.IsNullOrEmpty(piece.BestFor) ? Tier.Advanced : Tier.Basic;
                // Un nivel suma 1 a lo que la pieza ya hace bien; si no suma nada fijo, da movimiento (piernas) o las dos defensas.
                bool weapon = piece.Attack != null, legs = piece.Slot == Slot.Legs, plain = piece.Armor == 0 && piece.Shield == 0;
                bool armor = !weapon && (piece.Armor > 0 || plain && !legs), shield = !weapon && (piece.Shield > 0 || plain && !legs), moves = legs && plain;
                piece.Upgrade = new PieceUpgrade
                {
                    Damage = weapon ? 1 : 0, Armor = armor ? 1 : 0, Shield = shield ? 1 : 0, Move = moves ? 1 : 0,
                    MaxLevel = moves || armor && shield || piece.Armor > 2 || piece.Shield > 2 ? 1 : 2
                };
            }
        }

        /// <summary>Los robots nuevos aprovechan piezas que ya existían: arma, armadura y piernas de cada uno.</summary>
        private void MatchPieces()
        {
            foreach (var line in new[]
            {
                "jano rociador_acido manto_prisma piernas_reparadoras", "azor rifle_vigia chaleco_ligero piernas_carrera", "nautilo canon_riel coraza_titan amortiguadores",
                "parca cuchillas_gemelas coraza_recolectora deslizador", "pirana dispersor coraza_espinas turbinas", "brasa haz_prisma armadura_fenix piernas_blindadas",
                "nemea criocanon placas_reactivas botas_magneticas", "tejedora gancho_magnetico malla_aislante patas_arana", "orbita lanzagranadas erizo barreminas",
                "eco riel_pesado reactor_portatil piernas_aisladas"
            })
            {
                var ids = line.Split(' ');
                for (int i = 1; i < 4; i++) Pieces[ids[i]].BestFor = ids[0];
            }
        }

        /// <summary>Segunda tanda de armas: baratas para arrancar y caras para que valga la pena ahorrar.</summary>
        private void AddArsenal()
        {
            Weapon("cuchillas_gemelas", "Cuchillas Gemelas", 3, Attack(8, DamageType.Ballistic, Aim.Guided, 1));
            Weapon("dispersor", "Dispersor", 4, Attack(5, DamageType.Ballistic, Aim.Guided, 2)).Push = 1;
            Weapon("gancho_magnetico", "Gancho Magnético", 5, Attack(5, DamageType.Ballistic, Aim.Guided, 4)).Pull = 1;
            Weapon("rifle_vigia", "Rifle Vigía", 7, Attack(4, DamageType.Ballistic, Aim.Guided, 6)).Penetration = 1;
            Weapon("haz_prisma", "Haz Prisma", 7, Attack(6, DamageType.Energy, Aim.Line, 5)).IgnoresObstacles = true;
            Weapon("sanguijuela", "Sanguijuela", 8, Attack(4, DamageType.Energy, Aim.Guided, 3)).Drain = 2;
            Weapon("ejecutor", "Ejecutor", 9, Attack(5, DamageType.Ballistic, Aim.Guided, 3)).Finisher = 3;
            Weapon("canon_solar", "Cañón Solar", 12, Attack(8, DamageType.Energy, Aim.Cross, 4)).IgnoresObstacles = true;
            Weapon("lanzagranadas", "Lanzagranadas", 3, Attack(3, DamageType.Ballistic, Aim.Cross, 3));
            Weapon("rociador_acido", "Rociador Ácido", 6, Attack(3, DamageType.Ballistic, Aim.Guided, 3)).Corrode = 2;
            Weapon("criocanon", "Criocañón", 7, Attack(4, DamageType.Energy, Aim.Guided, 3)).Slow = 1;
            Weapon("riel_pesado", "Riel Pesado", 11, Attack(8, DamageType.Ballistic, Aim.Line, 6)).Penetration = 3;

            // Una por robot: combinan con su pasiva o con su forma de jugar.
            Weapon("filo_cometa", "Filo Cometa", 6, Attack(4, DamageType.Energy, Aim.Guided, 3), "vanta").Charge = 4;
            Weapon("canon_asedio", "Cañón de Asedio", 6, Attack(5, DamageType.Ballistic, Aim.Guided, 4), "bastion").Braced = 3;
            Weapon("lanza_estelar", "Lanza Estelar", 6, Attack(3, DamageType.Energy, Aim.Guided, 5), "aguja").IgnoresObstacles = true;
            Weapon("puno_demoledor", "Puño Demoledor", 5, Attack(7, DamageType.Ballistic, Aim.Guided, 3), "ariete").Pull = 2;
            Weapon("baliza_reina", "Baliza Reina", 7, Attack(3, DamageType.Energy, Aim.Guided, 4), "colmena").PerTroop = 1;
            Weapon("martillo_chatarra", "Martillo de Chatarra", 5, Attack(4, DamageType.Ballistic, Aim.Guided, 4), "forja").Hoard = 4;

            AttackDef Weapon(string id, string name, int cost, AttackDef attack, string bestFor = null)
            {
                Add(new PieceDef { Id = id, Name = name, Slot = Slot.Weapon, Cost = cost, Attack = attack, BestFor = bestFor });
                return attack;
            }
        }

        /// <summary>Segunda tanda de armaduras y piernas, a la par de las armas.</summary>
        private void AddOutfits()
        {
            Outfit(Slot.Armor, "chaleco_ligero", "Chaleco Ligero", 3).Armor = 1;
            Outfit(Slot.Armor, "malla_aislante", "Malla Aislante", 3).Shield = 1;
            Outfit(Slot.Armor, "placas_reactivas", "Placas Reactivas", 5).Soak = 2;
            var spikes = Outfit(Slot.Armor, "coraza_espinas", "Coraza de Púas", 5);
            spikes.Armor = spikes.Thorns = 1;
            var collector = Outfit(Slot.Armor, "coraza_recolectora", "Coraza Recolectora", 5);
            collector.Shield = collector.Income = 1;
            var titan = Outfit(Slot.Armor, "coraza_titan", "Coraza Titán", 7);
            titan.Armor = 4;
            titan.Move = -1;
            var prism = Outfit(Slot.Armor, "manto_prisma", "Manto Prisma", 7);
            prism.Shield = 4;
            prism.Move = -1;
            var phoenix = Outfit(Slot.Armor, "armadura_fenix", "Armadura Fénix", 7);
            phoenix.Armor = phoenix.Shield = 1;
            phoenix.LastStand = 2;
            var reactor = Outfit(Slot.Armor, "reactor_portatil", "Reactor Portátil", 6);
            reactor.Shield = reactor.Energy = 1;
            var hedgehog = Outfit(Slot.Armor, "erizo", "Erizo", 8);
            hedgehog.Armor = hedgehog.Thorns = 2;
            var core = Outfit(Slot.Armor, "nucleo_vital", "Núcleo Vital", 9);
            core.Shield = core.Repair = 2;
            var aegis = Outfit(Slot.Armor, "egida", "Égida", 11);
            aegis.Armor = aegis.Shield = 2;
            aegis.Soak = 1;

            Outfit(Slot.Legs, "piernas_blindadas", "Piernas Blindadas", 3).Armor = 1;
            Outfit(Slot.Legs, "piernas_aisladas", "Piernas Aisladas", 3).Shield = 1;
            var sweeper = Outfit(Slot.Legs, "barreminas", "Barreminas", 4);
            sweeper.Armor = 1;
            sweeper.MineProof = true;
            Outfit(Slot.Legs, "amortiguadores", "Amortiguadores", 4).Soak = 1;
            var magnets = Outfit(Slot.Legs, "botas_magneticas", "Botas Magnéticas", 5);
            magnets.Move = 1;
            magnets.Steady = true;
            var glider = Outfit(Slot.Legs, "deslizador", "Deslizador", 6);
            glider.Move = glider.Shield = 1;
            var medic = Outfit(Slot.Legs, "piernas_reparadoras", "Piernas Reparadoras", 6);
            medic.Armor = medic.Repair = 1;
            var spider = Outfit(Slot.Legs, "patas_arana", "Patas de Araña", 7);
            spider.Move = 1;
            spider.Leaps = true;
            Outfit(Slot.Legs, "piernas_carrera", "Piernas de Carrera", 7).Move = 2;
            var turbines = Outfit(Slot.Legs, "turbinas", "Turbinas", 9);
            turbines.Move = 2;
            turbines.Leaps = true;
            var quad = Outfit(Slot.Legs, "cuadrupedas", "Cuadrúpedas", 9);
            quad.Armor = 2;
            quad.Shield = 1;
            quad.Steady = true;
            var hover = Outfit(Slot.Legs, "levitadores", "Levitadores", 11);
            hover.Move = 2;
            hover.Armor = hover.Shield = 1;

            // Una armadura y unas piernas por robot.
            var veil = Outfit(Slot.Armor, "velo_estela", "Velo de Estela", 6, "vanta");
            veil.Armor = veil.Shield = 1;
            veil.Dash = 3;
            Outfit(Slot.Armor, "muro_andante", "Muro Andante", 6, "bastion").Firm = 3;
            var visor = Outfit(Slot.Armor, "visor_tactico", "Visor Táctico", 6, "aguja");
            visor.Armor = visor.Damage = 1;
            var shell = Outfit(Slot.Armor, "carcasa_choque", "Carcasa de Choque", 6, "ariete");
            shell.Armor = 1;
            shell.Thorns = 2;
            Outfit(Slot.Armor, "manto_colonia", "Manto de Colonia", 6, "colmena").Escort = 3;
            var welded = Outfit(Slot.Armor, "chapa_soldada", "Chapa Soldada", 5, "forja");
            welded.Armor = 1;
            welded.Hoard = 3;

            var comet = Outfit(Slot.Legs, "botas_cometa", "Botas Cometa", 6, "vanta");
            comet.Move = 1;
            comet.DashDamage = 2;
            var piles = Outfit(Slot.Legs, "pilotes", "Pilotes", 6, "bastion");
            piles.Armor = 1;
            piles.StillDamage = 2;
            piles.Steady = true;
            var tripod = Outfit(Slot.Legs, "tripode", "Trípode", 6, "aguja");
            tripod.Shield = 1;
            tripod.StillDamage = 2;
            var pistons = Outfit(Slot.Legs, "pistones_embestida", "Pistones de Embestida", 6, "ariete");
            pistons.Move = 1;
            pistons.Soak = 2;
            var queen = Outfit(Slot.Legs, "patas_reina", "Patas de Reina", 6, "colmena");
            queen.Deploy = 1;
            queen.Shield = queen.Escort = 1;
            var gather = Outfit(Slot.Legs, "piernas_recolectoras", "Piernas Recolectoras", 6, "forja");
            gather.Move = gather.Income = 1;

            PieceDef Outfit(Slot slot, string id, string name, int cost, string bestFor = null)
            {
                var piece = new PieceDef { Id = id, Name = name, Slot = slot, Cost = cost, BestFor = bestFor };
                Add(piece);
                return piece;
            }
        }

        private void AddLoadouts()
        {
            // Cada robot arranca con las tres piezas pensadas para él.
            string[] Starter(string weapon, string armor, string legs) => new[] { weapon, "enjambre_plasma", "blindaje_compuesto", "escudo_fase", "propulsores", "orugas", armor, legs };
            StarterLoadouts.Add(Build("Asalto veloz", "vanta", Starter("filo_cometa", "velo_estela", "botas_cometa"),
                "colibri:2 chatarrero:2 torreta:1 rafaga:2 granada:1 golpe_piston:2 misil_cazador:2 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:1"));
            StarterLoadouts.Add(Build("Línea firme", "bastion", Starter("canon_asedio", "muro_andante", "pilotes"),
                "colibri:1 muralla:2 torreta:1 chatarrero:1 nodriza:1 rafaga:2 granada:2 golpe_piston:1 misil_cazador:1 lanza_termica:1 placas_emergencia:2 barrera:2 reparacion:1 sobremarcha:1 estabilizadores:1"));
            StarterLoadouts.Add(Build("Tiro largo", "aguja", Starter("lanza_estelar", "visor_tactico", "tripode"),
                "torreta:2 muralla:1 chatarrero:2 colibri:1 rafaga:2 granada:1 dardo_tungsteno:1 misil_cazador:2 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:1"));
            StarterLoadouts.Add(Build("Choque frontal", "ariete", Starter("puno_demoledor", "carcasa_choque", "pistones_embestida"),
                "colibri:2 torreta:1 chatarrero:2 nodriza:1 rafaga:2 granada:1 golpe_piston:2 lanza_termica:1 impulso:2 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:2"));
            StarterLoadouts.Add(Build("Colonia", "colmena", Starter("baliza_reina", "manto_colonia", "patas_reina"),
                "colibri:2 muralla:1 torreta:1 chatarrero:2 nodriza:2 rafaga:2 granada:2 golpe_piston:1 misil_cazador:1 lanza_termica:1 impulso:1 placas_emergencia:1 barrera:1 reparacion:1 sobremarcha:1"));
            StarterLoadouts.Add(Build("Taller móvil", "forja", Starter("martillo_chatarra", "chapa_soldada", "piernas_recolectoras"),
                "colibri:1 muralla:1 torreta:1 chatarrero:2 nodriza:1 rafaga:2 granada:1 misil_cazador:2 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:2 municion_perforante:1 sobremarcha:1"));
            StarterLoadouts.Add(Build("Dos caras", "jano", Starter("rociador_acido", "manto_prisma", "piernas_reparadoras"),
                "colibri:1 torreta:1 muralla:1 chatarrero:2 nodriza:1 rafaga:2 granada:1 golpe_piston:1 misil_cazador:2 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:1"));
            StarterLoadouts.Add(Build("Pasada rasante", "azor", Starter("rifle_vigia", "chaleco_ligero", "piernas_carrera"),
                "torreta:2 muralla:1 chatarrero:2 colibri:1 rafaga:2 aguijon:1 dardo_tungsteno:1 misil_cazador:2 lanza_termica:2 placas_emergencia:1 barrera:1 reparacion:2 municion_perforante:1 sobremarcha:1"));
            StarterLoadouts.Add(Build("Aguas profundas", "nautilo", Starter("canon_riel", "coraza_titan", "amortiguadores"),
                "torreta:2 colibri:1 chatarrero:2 generador:1 rafaga:2 granada:1 misil_cazador:1 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:2 estabilizadores:1"));
            StarterLoadouts.Add(Build("Última cosecha", "parca", Starter("cuchillas_gemelas", "coraza_recolectora", "deslizador"),
                "colibri:2 torreta:2 chatarrero:2 muralla:1 nodriza:1 rafaga:2 granada:1 cuchilla_plasma:1 misil_cazador:2 lanza_termica:1 impulso:1 reparacion:2 placas_emergencia:1 barrera:1"));
            StarterLoadouts.Add(Build("Cardumen", "pirana", Starter("dispersor", "coraza_espinas", "turbinas"),
                "colibri:2 torreta:2 chatarrero:2 nodriza:1 rafaga:2 golpe_piston:1 cuchilla_plasma:2 misil_cazador:1 lanza_termica:1 impulso:1 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:1"));
            StarterLoadouts.Add(Build("Segundo fuego", "brasa", Starter("haz_prisma", "armadura_fenix", "piernas_blindadas"),
                "colibri:1 detonador:2 chatarrero:2 torreta:1 rafaga:2 granada_ionica:2 misil_cazador:1 lanza_termica:2 impulso:2 barrera:1 placas_emergencia:1 reparacion:2 sobremarcha:1"));
            StarterLoadouts.Add(Build("Gran cacería", "nemea", Starter("criocanon", "placas_reactivas", "botas_magneticas"),
                "colibri:2 torreta:2 chatarrero:2 nodriza:1 rafaga:2 granada:1 golpe_piston:1 cuchilla_plasma:2 misil_cazador:1 lanza_termica:1 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:1"));
            StarterLoadouts.Add(Build("Red tendida", "tejedora", Starter("gancho_magnetico", "malla_aislante", "patas_arana"),
                "torreta:2 muralla:2 chatarrero:2 nodriza:1 cepo:1 rafaga:2 arpon:1 granada:1 misil_cazador:1 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:2"));
            StarterLoadouts.Add(Build("Pozo de gravedad", "orbita", Starter("lanzagranadas", "erizo", "barreminas"),
                "torreta:2 colibri:1 chatarrero:2 escudero:1 rafaga:2 granada:2 granada_ionica:2 cuchilla_plasma:1 lanza_termica:1 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:1 impulso:1"));
            StarterLoadouts.Add(Build("Doble disparo", "eco", Starter("riel_pesado", "reactor_portatil", "piernas_aisladas"),
                "torreta:1 muralla:1 chatarrero:2 generador:1 rafaga:2 granada:1 dardo_tungsteno:2 misil_cazador:2 lanza_termica:2 cuchilla_plasma:1 impulso:1 placas_emergencia:1 barrera:1 reparacion:2"));

            Rivals.Add(new RivalDef
            {
                Id = "oxido", Name = "Óxido", Description = "Agresivo y casi todo balístico. Comprá armadura a tiempo.",
                Colors = "9A5233,54483F,", Arena = "desguace", Aggression = 1.3f, Adaptation = 0.6f,
                PrizeCards = { "mina", "modulo_combate", "corrosion", "mastin" }, PrizePieces = { "placa_mixta", "ejecutor" },
                Loadout = Build("Desguace", "vanta", new[] { "canon_riel", "mortero_nova", "blindaje_compuesto", "placa_mixta", "propulsores", "saltadoras", "ejecutor", "cuadrupedas" },
                    "colibri:2 rafaga:2 granada:2 golpe_piston:2 misil_cazador:2 mina:2 impulso:2 municion_perforante:2 sobremarcha:2 corrosion:1 placas_emergencia:1")
            });
            Rivals.Add(new RivalDef
            {
                Id = "cizalla", Name = "Cizalla", Description = "Muerde de cerca y se escapa. Cerrale el paso y pegale de lejos.",
                Colors = "1F6F6B,2B3A44,", Aggression = 1.4f, Adaptation = 0.7f,
                PrizeCards = { "espinas", "rayo_perforador", "saqueador", "avispa" }, PrizePieces = { "cuadrupedas", "nucleo_vital" },
                Loadout = Build("Frenesí", "pirana", new[] { "dispersor", "cuchillas_gemelas", "coraza_espinas", "blindaje_compuesto", "turbinas", "propulsores", "cuadrupedas", "nucleo_vital" },
                    "colibri:2 avispa:2 saqueador:1 chatarrero:1 rafaga:2 golpe_piston:2 cuchilla_plasma:2 misil_cazador:1 lanza_termica:1 espinas:1 impulso:1 reparacion:2 sobremarcha:1 barrera:1")
            });
            Rivals.Add(new RivalDef
            {
                Id = "telar", Name = "Telar", Description = "Llena el piso de trampas. Mirá por dónde pasás y disparales antes.",
                Colors = "4C5F2E,2F2A24,", Arena = "desguace", Aggression = 0.8f, Adaptation = 1f,
                PrizeCards = { "mina_pesada", "sabotaje", "domo", "fortificar" }, PrizePieces = { "levitadores", "sanguijuela" },
                Loadout = Build("Hilo tenso", "tejedora", new[] { "gancho_magnetico", "enjambre_plasma", "malla_aislante", "escudo_fase", "blindaje_compuesto", "patas_arana", "orugas", "levitadores" },
                    "torreta:2 muralla:1 domo:1 chatarrero:1 nodriza:1 cepo:2 mina:2 mina_pesada:1 rafaga:2 arpon:1 misil_cazador:1 lanza_termica:1 sabotaje:1 barrera:1 reparacion:2")
            });
            Rivals.Add(new RivalDef
            {
                Id = "ceniza", Name = "Ceniza", Description = "Explota y vuelve de la derrota. Guardá un golpe fuerte para la segunda vez.",
                Colors = "2E2A2E,7A2B22,", Arena = "glaciar", Aggression = 1.2f, Adaptation = 1f,
                PrizeCards = { "sobrecarga", "bombardeo", "sifon", "halcon" }, PrizePieces = { "mortero_nova" },
                Loadout = Build("Tierra quemada", "brasa", new[] { "haz_prisma", "mortero_nova", "enjambre_plasma", "armadura_fenix", "blindaje_compuesto", "escudo_fase", "piernas_blindadas", "propulsores" },
                    "colibri:2 detonador:2 halcon:1 chatarrero:2 rafaga:2 granada_ionica:2 granada:1 bombardeo:1 sobrecarga:1 lanza_termica:1 sifon:1 impulso:2 barrera:1 reparacion:1")
            });
            Rivals.Add(new RivalDef
            {
                Id = "voltaje", Name = "Voltaje", Description = "Energía guiada y tropas. Usá escudo y cortale la línea de tiro.",
                Colors = "5B4C8F,34305A,", Arena = "reactor", Aggression = 0.9f, Adaptation = 0.8f,
                PrizeCards = { "lince", "senuelo", "interferencia", "tesla" }, PrizePieces = { "saltadoras" },
                Loadout = Build("Enjambre", "bastion", new[] { "enjambre_plasma", "blindaje_compuesto", "escudo_fase", "placa_mixta", "propulsores", "orugas", "sanguijuela", "nucleo_vital" },
                    "lince:1 tesla:1 senuelo:1 nodriza:1 faro:1 muralla:1 colibri:2 chatarrero:1 rafaga:1 lanza_termica:1 granada:1 misil_cazador:2 barrera:2 placas_emergencia:1 reparacion:1 interferencia:2")
            });
            Rivals.Add(new RivalDef
            {
                Id = "relevo", Name = "Relevo", Description = "Cambia de forma y de piezas según las tuyas. Adaptate más de una vez.",
                Colors = "F2F4F8,A88B4A,", Aggression = 1f, Adaptation = 1.6f,
                PrizeCards = { "faro", "pulso_emp", "coloso", "golpe_gracia" }, PrizePieces = { "canon_solar" },
                Loadout = Build("Recambio", "jano", new[] { "canon_riel", "enjambre_plasma", "blindaje_compuesto", "escudo_fase", "manto_prisma", "propulsores", "piernas_reparadoras", "canon_solar" },
                    "lince:2 nodriza:1 faro:1 chatarrero:2 rafaga:2 lanza_termica:2 misil_cazador:2 sobrecarga:1 golpe_gracia:1 barrera:1 placas_emergencia:1 reparacion:2 pulso_emp:1 impulso:1")
            });
        }

        private static Loadout Build(string name, string main, string[] hangar, string deck)
        {
            var loadout = new Loadout { Name = name, MainId = main };
            loadout.Hangar.AddRange(hangar);
            foreach (var entry in deck.Split(' '))
            {
                var parts = entry.Split(':');
                for (int i = 0; i < int.Parse(parts[1]); i++) loadout.Deck.Add(parts[0]);
            }
            return loadout;
        }

        private static AttackDef Attack(int damage, DamageType type, Aim aim, int range) =>
            new AttackDef { Damage = damage, Type = type, Aim = aim, Range = range };

        private void AddTroop(int energy, TroopDef troop) =>
            Add(new CardDef { Id = troop.Id, Name = troop.Name, Kind = CardKind.Troop, Energy = energy, Troop = troop });

        private void AddAttack(string id, string name, int energy, AttackDef attack) =>
            Add(new CardDef { Id = id, Name = name, Kind = CardKind.Attack, Energy = energy, Attack = attack });

        private void AddSupport(string id, string name, int energy, SupportEffect effect, int amount, int range = 0, int turns = 1) =>
            Add(new CardDef { Id = id, Name = name, Kind = CardKind.Support, Energy = energy, Effect = effect, Amount = amount, Range = range, Turns = turns });
    }
}
