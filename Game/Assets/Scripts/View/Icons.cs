using System;
using CardGame.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.View
{
    public enum Icon
    {
        None, Ballistic, Energy, Armor, Shield, Move, Scrap, Life, Target, Threat, Clear, Cards, Troop, Up, Down, Mine, Blast, Fist, Missile,
        Decoy, Repair, Pierce, Chip, Drop, NoSignal, Pulse, Flag, Deploy, Plan, You, Enemy, Speed, Check, Lock
    }

    /// <summary>Ícono dibujado con líneas: se ve nítido a cualquier tamaño y toma el color que haga falta.</summary>
    public sealed class IconView : VisualElement
    {
        public IconView(Icon icon, float size, Color color)
        {
            pickingMode = PickingMode.Ignore;
            style.width = style.height = size;
            style.flexShrink = 0;
            generateVisualContent += context => Draw(context.painter2D, icon, new Rect(0, 0, size, size), color);
        }

        public static Icon Of(DamageType type) => type == DamageType.Ballistic ? Icon.Ballistic : Icon.Energy;

        public static Icon Of(int phase)
        {
            switch (phase)
            {
                case 0: return Icon.Chip;
                case 1: return Icon.Up;
                case 2: return Icon.Deploy;
                case 3: return Icon.Move;
                case 4: return Icon.Target;
                case 5: return Icon.Flag;
                default: return Icon.Plan;
            }
        }

        /// <summary>Dibujo principal de una carta que no tiene modelo.</summary>
        public static Icon Of(CardDef card)
        {
            if (card.Kind == CardKind.Troop) return Icon.Troop;
            if (card.Kind == CardKind.Mine) return Icon.Mine;
            if (card.Kind == CardKind.Attack)
            {
                if (card.Attack.Push > 0) return Icon.Fist;
                if (card.Attack.Aim == Aim.Cross) return Icon.Blast;
                if (card.Attack.Aim == Aim.Cell) return Icon.Pulse;
                if (card.Attack.Aim == Aim.Line) return Icon.Pierce;
                return card.Attack.Range > 3 ? Icon.Missile : Icon.Ballistic;
            }
            switch (card.Effect)
            {
                case SupportEffect.Move: return Icon.Move;
                case SupportEffect.Armor: return Icon.Armor;
                case SupportEffect.Shield: return Icon.Shield;
                case SupportEffect.Decoy: return Icon.Decoy;
                case SupportEffect.Repair: return Icon.Repair;
                case SupportEffect.Penetration: return Icon.Pierce;
                case SupportEffect.Overdrive: return Icon.Up;
                case SupportEffect.TroopModule: return Icon.Chip;
                case SupportEffect.Corrosion: return Icon.Drop;
                case SupportEffect.Interference: return Icon.NoSignal;
                case SupportEffect.Fortify:
                case SupportEffect.Stabilize: return Icon.Armor;
                case SupportEffect.FieldRepair:
                case SupportEffect.Regen: return Icon.Repair;
                case SupportEffect.Recycle: return Icon.Scrap;
                case SupportEffect.Supplies: return Icon.Cards;
                case SupportEffect.Rally: return Icon.Flag;
                case SupportEffect.Thorns: return Icon.Blast;
                case SupportEffect.Sabotage: return Icon.Down;
                default: return Icon.Pulse;
            }
        }

        public static void Draw(Painter2D p, Icon icon, Rect r, Color color)
        {
            Vector2 At(float x, float y) => new Vector2(r.x + x * r.width, r.y + y * r.height);
            p.fillColor = p.strokeColor = color;
            p.lineWidth = Mathf.Max(1.5f, r.width * 0.09f);
            p.lineJoin = LineJoin.Miter;
            p.lineCap = LineCap.Butt;

            void Path(float[] v)
            {
                p.BeginPath();
                p.MoveTo(At(v[0], v[1]));
                for (int i = 2; i < v.Length; i += 2) p.LineTo(At(v[i], v[i + 1]));
            }
            void Fill(params float[] v) { Path(v); p.ClosePath(); p.Fill(); }
            void Outline(params float[] v) { Path(v); p.ClosePath(); p.Stroke(); }
            void Line(params float[] v) { Path(v); p.Stroke(); }
            void Arc(float x, float y, float radius, float from, float to, bool fill = false)
            {
                p.BeginPath();
                p.Arc(At(x, y), radius * r.width, from, to);
                if (fill) p.Fill(); else p.Stroke();
            }

            switch (icon)
            {
                case Icon.Ballistic:
                    foreach (float x in new[] { 0.12f, 0.41f, 0.70f }) Fill(x, 0.85f, x, 0.38f, x + 0.09f, 0.15f, x + 0.18f, 0.38f, x + 0.18f, 0.85f);
                    break;
                case Icon.Energy: Fill(0.58f, 0.05f, 0.2f, 0.56f, 0.45f, 0.56f, 0.38f, 0.95f, 0.8f, 0.4f, 0.54f, 0.4f); break;
                case Icon.Armor: Fill(0.5f, 0.06f, 0.88f, 0.2f, 0.84f, 0.6f, 0.5f, 0.95f, 0.16f, 0.6f, 0.12f, 0.2f); break;
                case Icon.Shield:
                    Outline(0.5f, 0.08f, 0.87f, 0.29f, 0.87f, 0.71f, 0.5f, 0.92f, 0.13f, 0.71f, 0.13f, 0.29f);
                    Fill(0.5f, 0.32f, 0.66f, 0.41f, 0.66f, 0.59f, 0.5f, 0.68f, 0.34f, 0.59f, 0.34f, 0.41f);
                    break;
                case Icon.Move: foreach (float x in new[] { 0.08f, 0.44f }) Fill(x, 0.15f, x + 0.18f, 0.15f, x + 0.46f, 0.5f, x + 0.18f, 0.85f, x, 0.85f, x + 0.26f, 0.5f); break;
                case Icon.Scrap:
                    Outline(0.28f, 0.12f, 0.72f, 0.12f, 0.94f, 0.5f, 0.72f, 0.88f, 0.28f, 0.88f, 0.06f, 0.5f);
                    Arc(0.5f, 0.5f, 0.16f, 0, 360);
                    break;
                case Icon.Life:
                case Icon.Repair:
                    Fill(0.36f, 0.1f, 0.64f, 0.1f, 0.64f, 0.36f, 0.9f, 0.36f, 0.9f, 0.64f, 0.64f, 0.64f, 0.64f, 0.9f, 0.36f, 0.9f, 0.36f, 0.64f, 0.1f, 0.64f, 0.1f, 0.36f, 0.36f, 0.36f);
                    break;
                case Icon.Target:
                    Arc(0.5f, 0.5f, 0.3f, 0, 360);
                    Line(0.5f, 0.02f, 0.5f, 0.34f); Line(0.5f, 0.66f, 0.5f, 0.98f); Line(0.02f, 0.5f, 0.34f, 0.5f); Line(0.66f, 0.5f, 0.98f, 0.5f);
                    break;
                case Icon.Threat:
                    Outline(0.5f, 0.1f, 0.94f, 0.88f, 0.06f, 0.88f);
                    Line(0.5f, 0.36f, 0.5f, 0.62f); Line(0.5f, 0.69f, 0.5f, 0.79f);
                    break;
                case Icon.Clear: Line(0.18f, 0.18f, 0.82f, 0.82f); Line(0.82f, 0.18f, 0.18f, 0.82f); break;
                case Icon.Cards: Outline(0.32f, 0.08f, 0.9f, 0.08f, 0.9f, 0.76f, 0.32f, 0.76f); Line(0.2f, 0.24f, 0.1f, 0.24f, 0.1f, 0.92f, 0.68f, 0.92f, 0.68f, 0.84f); break;
                case Icon.Troop:
                    Fill(0.22f, 0.2f, 0.78f, 0.2f, 0.9f, 0.42f, 0.9f, 0.5f, 0.1f, 0.5f, 0.1f, 0.42f);
                    Fill(0.16f, 0.6f, 0.84f, 0.6f, 0.7f, 0.88f, 0.3f, 0.88f);
                    break;
                case Icon.Up: foreach (float y in new[] { 0.08f, 0.44f }) Fill(0.5f, y, 0.88f, y + 0.3f, 0.88f, y + 0.48f, 0.5f, y + 0.2f, 0.12f, y + 0.48f, 0.12f, y + 0.3f); break;
                case Icon.Down: foreach (float y in new[] { 0.08f, 0.44f }) Fill(0.5f, y + 0.48f, 0.88f, y + 0.18f, 0.88f, y, 0.5f, y + 0.28f, 0.12f, y, 0.12f, y + 0.18f); break;
                case Icon.Mine:
                    Arc(0.5f, 0.5f, 0.24f, 0, 360, true);
                    for (int i = 0; i < 8; i++)
                    {
                        float a = Mathf.PI * i / 4, x = Mathf.Cos(a), y = Mathf.Sin(a);
                        Line(0.5f + x * 0.2f, 0.5f + y * 0.2f, 0.5f + x * 0.45f, 0.5f + y * 0.45f);
                    }
                    break;
                case Icon.Blast:
                    var star = new float[32];
                    for (int i = 0; i < 16; i++)
                    {
                        float a = Mathf.PI * i / 8, d = i % 2 == 0 ? 0.47f : 0.24f;
                        star[i * 2] = 0.5f + Mathf.Cos(a) * d;
                        star[i * 2 + 1] = 0.5f + Mathf.Sin(a) * d;
                    }
                    Outline(star);
                    Arc(0.5f, 0.5f, 0.1f, 0, 360, true);
                    break;
                case Icon.Fist:
                    Fill(0.05f, 0.34f, 0.4f, 0.34f, 0.4f, 0.66f, 0.05f, 0.66f);
                    Fill(0.45f, 0.2f, 0.66f, 0.2f, 0.66f, 0.8f, 0.45f, 0.8f);
                    Line(0.76f, 0.24f, 0.9f, 0.14f); Line(0.76f, 0.5f, 0.97f, 0.5f); Line(0.76f, 0.76f, 0.9f, 0.86f);
                    break;
                case Icon.Missile:
                    Fill(0.92f, 0.08f, 0.86f, 0.36f, 0.46f, 0.76f, 0.24f, 0.54f, 0.64f, 0.14f);
                    Fill(0.3f, 0.4f, 0.12f, 0.44f, 0.2f, 0.56f); Fill(0.6f, 0.7f, 0.56f, 0.88f, 0.44f, 0.8f);
                    Line(0.24f, 0.76f, 0.06f, 0.94f);
                    break;
                case Icon.Decoy:
                    Outline(0.3f, 0.1f, 0.7f, 0.1f, 0.88f, 0.4f, 0.7f, 0.88f, 0.3f, 0.88f, 0.12f, 0.4f);
                    Line(0.28f, 0.42f, 0.44f, 0.42f); Line(0.56f, 0.42f, 0.72f, 0.42f);
                    break;
                case Icon.Pierce:
                    Fill(0.95f, 0.5f, 0.56f, 0.28f, 0.56f, 0.72f);
                    Line(0.04f, 0.5f, 0.6f, 0.5f); Line(0.34f, 0.12f, 0.34f, 0.36f); Line(0.34f, 0.64f, 0.34f, 0.88f);
                    break;
                case Icon.Chip:
                    Outline(0.24f, 0.24f, 0.76f, 0.24f, 0.76f, 0.76f, 0.24f, 0.76f);
                    Fill(0.4f, 0.4f, 0.6f, 0.4f, 0.6f, 0.6f, 0.4f, 0.6f);
                    foreach (float v in new[] { 0.38f, 0.62f }) { Line(v, 0.04f, v, 0.2f); Line(v, 0.8f, v, 0.96f); Line(0.04f, v, 0.2f, v); Line(0.8f, v, 0.96f, v); }
                    break;
                case Icon.Drop: Fill(0.5f, 0.05f, 0.78f, 0.48f, 0.8f, 0.7f, 0.65f, 0.9f, 0.5f, 0.95f, 0.35f, 0.9f, 0.2f, 0.7f, 0.22f, 0.48f); break;
                case Icon.NoSignal:
                    Arc(0.5f, 0.82f, 0.6f, 225, 315); Arc(0.5f, 0.82f, 0.34f, 225, 315); Arc(0.5f, 0.82f, 0.09f, 0, 360, true);
                    Line(0.14f, 0.1f, 0.86f, 0.94f);
                    break;
                case Icon.Pulse:
                    Arc(0.5f, 0.5f, 0.42f, 0, 360);
                    Fill(0.55f, 0.2f, 0.32f, 0.54f, 0.47f, 0.54f, 0.43f, 0.8f, 0.69f, 0.43f, 0.53f, 0.43f);
                    break;
                case Icon.Flag: Line(0.22f, 0.06f, 0.22f, 0.95f); Fill(0.26f, 0.1f, 0.88f, 0.32f, 0.26f, 0.56f); break;
                case Icon.Deploy: Fill(0.38f, 0.05f, 0.62f, 0.05f, 0.62f, 0.34f, 0.82f, 0.34f, 0.5f, 0.68f, 0.18f, 0.34f, 0.38f, 0.34f); Line(0.08f, 0.68f, 0.08f, 0.9f, 0.92f, 0.9f, 0.92f, 0.68f); break;
                case Icon.Plan: Line(0.14f, 0.86f, 0.14f, 0.5f, 0.54f, 0.5f, 0.54f, 0.2f); Fill(0.32f, 0.26f, 0.54f, 0.02f, 0.76f, 0.26f); Arc(0.8f, 0.8f, 0.1f, 0, 360, true); break;
                case Icon.You: Fill(0.5f, 0.1f, 0.92f, 0.86f, 0.5f, 0.66f, 0.08f, 0.86f); break;
                case Icon.Enemy: Fill(0.5f, 0.04f, 0.96f, 0.5f, 0.5f, 0.96f, 0.04f, 0.5f); break;
                case Icon.Speed: Fill(0.08f, 0.15f, 0.5f, 0.5f, 0.08f, 0.85f); Fill(0.5f, 0.15f, 0.92f, 0.5f, 0.5f, 0.85f); break;
                case Icon.Lock: Fill(0.14f, 0.44f, 0.86f, 0.44f, 0.86f, 0.94f, 0.14f, 0.94f); Line(0.28f, 0.44f, 0.28f, 0.22f, 0.4f, 0.09f, 0.6f, 0.09f, 0.72f, 0.22f, 0.72f, 0.44f); break;
                case Icon.Check: Line(0.12f, 0.52f, 0.4f, 0.8f, 0.88f, 0.2f); break;
            }
        }
    }
}
