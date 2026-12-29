using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>
    /// Két egység ütközése (a specifikáció P4 pillére). Az érintkező alkatrészpárok
    /// kölcsönösen sebzik egymást, az egységek pedig szétpattannak. Mivel az ütközés után
    /// távolodnak, egy kontaktus csak egyszer sebez; újabb sebzéshez újra össze kell ütközniük.
    /// </summary>
    public static class Collision
    {
        // Hangolandó értékek.
        private const float MassDamage = 0.2f;
        private const float SpeedDamage = 0.1f;
        private const float Bounciness = 0.3f;
        private const float MinSeparationSpeed = 1f;

        // A pontosan egymás mellett álló alkatrészek még nem érintkeznek.
        private const float MinPenetration = 0.001f;

        private readonly struct Contact
        {
            public readonly StructurePart PartA;
            public readonly StructurePart PartB;

            public Contact(StructurePart partA, StructurePart partB)
            {
                PartA = partA;
                PartB = partB;
            }
        }

        /// <summary>
        /// Szétválasztja az egymásba érő egységeket, és ha közeledtek, elszámolja a sebzést.
        /// </summary>
        /// <returns>Az ütközés relatív sebessége, vagy nulla, ha nem történt ütközés.</returns>
        public static float Resolve(BattleUnit a, BattleUnit b)
        {
            List<Contact> contacts = FindContacts(a, b, out float offsetX, out float offsetY, out float depthX, out float depthY);
            if (contacts.Count == 0)
            {
                return 0f;
            }

            // Amelyik irányban kevésbé értek egymásba, abból az irányból ütköztek.
            return depthX <= depthY
                ? ResolveHorizontal(a, b, contacts, offsetX >= 0f, depthX)
                : ResolveVertical(a, b, contacts, offsetY >= 0f, depthY);
        }

        private static List<Contact> FindContacts(
            BattleUnit a, BattleUnit b,
            out float offsetX, out float offsetY, out float depthX, out float depthY)
        {
            var contacts = new List<Contact>();
            offsetX = offsetY = depthX = depthY = 0f;
            foreach (StructurePart partA in a.Structure.Parts)
            {
                foreach (StructurePart partB in b.Structure.Parts)
                {
                    float dx = b.PartX(partB) - a.PartX(partA);
                    float dy = b.PartY(partB) - a.PartY(partA);
                    float penetrationX = 1f - Math.Abs(dx);
                    float penetrationY = 1f - Math.Abs(dy);
                    if (penetrationX <= MinPenetration || penetrationY <= MinPenetration)
                    {
                        continue;
                    }

                    contacts.Add(new Contact(partA, partB));
                    offsetX += dx;
                    offsetY += dy;
                    depthX = Math.Max(depthX, penetrationX);
                    depthY = Math.Max(depthY, penetrationY);
                }
            }

            return contacts;
        }

        private static float ResolveHorizontal(
            BattleUnit a, BattleUnit b, List<Contact> contacts, bool aIsFirst, float depth)
        {
            BattleUnit left = aIsFirst ? a : b;
            BattleUnit right = aIsFirst ? b : a;
            float leftShare = right.Structure.TotalMass / (left.Structure.TotalMass + right.Structure.TotalMass);
            left.Push(-depth * leftShare, 0f);
            right.Push(depth * (1f - leftShare), 0f);

            float closingSpeed = left.VelocityX - right.VelocityX;
            if (closingSpeed <= 0f)
            {
                return 0f;
            }

            Damage(a, b, contacts, closingSpeed);

            // Lendületmegmaradás; a könnyebb egység lökődik nagyobbat.
            float change = closingSpeed + SeparationSpeed(closingSpeed);
            left.VelocityX -= change * leftShare;
            right.VelocityX += change * (1f - leftShare);
            return closingSpeed;
        }

        private static float ResolveVertical(
            BattleUnit a, BattleUnit b, List<Contact> contacts, bool aIsFirst, float depth)
        {
            BattleUnit lower = aIsFirst ? a : b;
            BattleUnit upper = aIsFirst ? b : a;

            // A talajon álló egységet nem lehet lejjebb nyomni, ezért csak a fölső mozdul.
            float lowerShare = lower.IsOnGround
                ? 0f
                : upper.Structure.TotalMass / (lower.Structure.TotalMass + upper.Structure.TotalMass);
            lower.Push(0f, -depth * lowerShare);
            upper.Push(0f, depth * (1f - lowerShare));

            float closingSpeed = lower.VelocityY - upper.VelocityY;
            if (closingSpeed <= 0f)
            {
                return 0f;
            }

            Damage(a, b, contacts, closingSpeed);

            float change = closingSpeed + SeparationSpeed(closingSpeed);
            lower.VelocityY -= change * lowerShare;
            upper.VelocityY += change * (1f - lowerShare);
            return closingSpeed;
        }

        private static void Damage(BattleUnit unit, StructurePart part, float damage)
        {
            if (unit.CanBeDamaged(part))
            {
                part.TakeDamage(damage);
            }
        }

        private static float SeparationSpeed(float closingSpeed) =>
            Math.Max(closingSpeed * Bounciness, MinSeparationSpeed);

        private static void Damage(BattleUnit a, BattleUnit b, List<Contact> contacts, float closingSpeed)
        {
            float massA = a.Structure.TotalMass;
            float massB = b.Structure.TotalMass;
            float speedFactor = 1f + SpeedDamage * closingSpeed;
            foreach (Contact contact in contacts)
            {
                Damage(b, contact.PartB, (contact.PartA.Stats.Attack + MassDamage * massA) * speedFactor);
                Damage(a, contact.PartA, (contact.PartB.Stats.Attack + MassDamage * massB) * speedFactor);
            }
        }
    }
}
