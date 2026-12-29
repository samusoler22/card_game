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
            c.AddLoadouts();
            return c;
        }

        private void AddLoadouts()
        {
            var starterPieces = new[] { "canon_riel", "enjambre_plasma", "blindaje_compuesto", "escudo_fase", "propulsores", "orugas" };
            StarterLoadouts.Add(Build("Asalto veloz", "vanta", starterPieces,
                "colibri:2 chatarrero:2 rafaga:2 granada:1 golpe_piston:2 misil_cazador:2 lanza_termica:1 impulso:2 placas_emergencia:1 barrera:1 reparacion:1 municion_perforante:1 sobremarcha:2"));
            StarterLoadouts.Add(Build("Línea firme", "bastion", starterPieces,
                "colibri:1 muralla:2 torreta:2 chatarrero:1 nodriza:1 rafaga:2 granada:2 misil_cazador:1 lanza_termica:2 placas_emergencia:2 barrera:2 reparacion:2"));
            StarterLoadouts.Add(Build("Tiro largo", "aguja", starterPieces,
                "torreta:2 muralla:2 chatarrero:1 rafaga:2 granada:1 misil_cazador:2 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:1 municion_perforante:2 sobremarcha:2"));
            StarterLoadouts.Add(Build("Choque frontal", "ariete", starterPieces,
                "colibri:2 torreta:1 chatarrero:2 nodriza:1 rafaga:2 granada:1 golpe_piston:2 lanza_termica:1 impulso:2 placas_emergencia:1 barrera:1 reparacion:2 sobremarcha:2"));
            StarterLoadouts.Add(Build("Colonia", "colmena", starterPieces,
                "colibri:2 muralla:2 torreta:2 chatarrero:2 nodriza:2 rafaga:2 granada:1 misil_cazador:1 lanza_termica:1 impulso:1 placas_emergencia:1 barrera:1 reparacion:2"));
            StarterLoadouts.Add(Build("Taller móvil", "forja", starterPieces,
                "colibri:1 muralla:1 torreta:1 chatarrero:2 nodriza:1 rafaga:2 granada:1 misil_cazador:2 lanza_termica:2 impulso:1 placas_emergencia:1 barrera:1 reparacion:2 municion_perforante:1 sobremarcha:1"));

            Rivals.Add(new RivalDef
            {
                Id = "oxido", Name = "Óxido", Description = "Agresivo y casi todo balístico. Comprá armadura a tiempo.",
                Aggression = 1.3f, Adaptation = 0.6f,
                PrizeCards = { "mina", "modulo_combate", "corrosion" }, PrizePieces = { "placa_mixta" },
                Loadout = Build("Desguace", "vanta", new[] { "canon_riel", "mortero_nova", "blindaje_compuesto", "placa_mixta", "propulsores", "saltadoras" },
                    "colibri:2 rafaga:2 granada:2 golpe_piston:2 misil_cazador:2 mina:2 impulso:2 municion_perforante:2 sobremarcha:2 corrosion:1 placas_emergencia:1")
            });
            Rivals.Add(new RivalDef
            {
                Id = "voltaje", Name = "Voltaje", Description = "Energía guiada y tropas. Usá escudo y cortale la línea de tiro.",
                Aggression = 0.9f, Adaptation = 0.8f,
                PrizeCards = { "lince", "senuelo", "interferencia" }, PrizePieces = { "saltadoras" },
                Loadout = Build("Enjambre", "bastion", new[] { "enjambre_plasma", "blindaje_compuesto", "escudo_fase", "placa_mixta", "propulsores", "orugas" },
                    "lince:2 nodriza:1 faro:1 muralla:1 colibri:2 lanza_termica:2 granada:2 misil_cazador:2 barrera:2 placas_emergencia:2 reparacion:1 interferencia:1 chatarrero:1")
            });
            Rivals.Add(new RivalDef
            {
                Id = "relevo", Name = "Relevo", Description = "Cambia de piezas según las tuyas. Adaptate más de una vez.",
                Aggression = 1f, Adaptation = 1.6f,
                PrizeCards = { "faro", "sobrecarga", "pulso_emp" }, PrizePieces = { "mortero_nova" },
                Loadout = Build("Recambio", "vanta", new[] { "canon_riel", "enjambre_plasma", "blindaje_compuesto", "escudo_fase", "propulsores", "saltadoras" },
                    "lince:2 nodriza:2 faro:1 chatarrero:1 modulo_combate:1 lanza_termica:2 misil_cazador:2 sobrecarga:1 barrera:1 placas_emergencia:1 reparacion:2 corrosion:1 pulso_emp:1 interferencia:1 impulso:1")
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
