using System;

namespace MilitaryShut.Core.Entities
{
    
    public enum BrigadeType
    {
        None,
        TankBrigade,
        PlaneBrigade,
        DroneBrigade,
        StormTrBrigade
    }

    public abstract class Entity
    {
        protected double currentHealth;
        protected double currentMovement;
        protected double currentStrength;
        protected double currentDefence;
        protected double currentIntellegence;
        public BrigadeType SelectedBrigade = BrigadeType.None;
        protected int points {get; set;}

        public double MinHealth {get; protected set;}
        public double MinMovement {get; protected set;}
        public double MinStrength {get; protected set;}
        public double MinDefence {get; protected set;}
        public double MinIntellegence {get; protected set;}

        public double MaxHealth {get; protected set;}
        public double MaxMovement {get; protected set;}
        public double MaxStrength {get; protected set;}
        public double MaxDefence {get; protected set;}
        public double MaxIntellegence {get; protected set;}
        public int MaxPoints {get; protected set;}
        public int Points
        {
            get {return points;}
            set
            {
                if(value < 0)
                {
                    points = 0;
                }
                else if(value > MaxPoints)
                {
                    points = MaxPoints;
                }
            }
        }

        public double CurrentHealth
        {
            get {return currentHealth;}
            set {SetMaxAndMin(value, MinHealth, MaxHealth);}
        }
        public double CurrentMovement
        {
            get {return currentHealth;}
            set {SetMaxAndMin(value, MinMovement, MaxMovement);}
        }
        public double CurrentStrength
        {
            get {return currentHealth;}
            set {SetMaxAndMin(value, MinStrength, MaxStrength);}
        }
        public double CurrentDefence
        {
            get {return currentHealth;}
            set {SetMaxAndMin(value, MinDefence, MaxDefence);}
        }
        public double CurrentIntellegence
        {
            get {return currentIntellegence;}
            set {SetMaxAndMin(value, MinIntellegence, MaxIntellegence);}
        }

        protected Entity()
        {
        }

        protected Entity(double currentHealth, double minHealth, double maxHealth,
                        double currentMovement, double minMovement, double maxMovement,
                        double currentStrength, double minStrength, double maxStrength,
                        double currentDefence, double minDefence, double maxDefence,
                        double currentIntellegence, double minIntellegence, double maxIntellegence, int startPoints)
        {
            MinHealth = minHealth;
            MaxHealth = maxHealth;
            CurrentHealth = currentHealth;

            MinMovement = minMovement;
            MaxMovement = maxMovement;
            CurrentMovement = currentMovement;

            MinStrength = minStrength;
            MaxStrength = maxStrength;
            CurrentStrength = currentStrength;

            MinDefence = minDefence;
            MaxDefence = maxDefence;
            CurrentDefence = currentDefence;

            MinIntellegence = minIntellegence;
            MaxIntellegence = maxIntellegence;
            CurrentIntellegence = currentIntellegence;

            Points = startPoints;

        }

        public double SetMaxAndMin(double value, double min, double max)
        {
            if(value < min)
            {
                return value = min;
            }
            if(value > max)
            {
                return value = max;
            }
            return value;
        }

        public int GetBrigadeCost(BrigadeType type)
        {
            switch(type)
            {
                case BrigadeType.TankBrigade:
                    return 25;
                    case BrigadeType.PlaneBrigade:
                    return 20;
                    case BrigadeType.DroneBrigade:
                    return 15;
                    case BrigadeType.StormTrBrigade:
                    return 5;
                default:
                    return 0;
            }
        }

        public double Attack()
        {
            if (CurrentHealth <= 0)
                return 0;
            
            double tempStrength = CurrentStrength;
            double tempMovement = CurrentMovement;
            switch(SelectedBrigade)
            {
                case BrigadeType.TankBrigade:
                    CurrentHealth += 15;
                    tempStrength += 25;
                    break;
                case BrigadeType.PlaneBrigade:
                    CurrentHealth += 5;
                    tempMovement += 15;
                    tempStrength += 10;
                    break;    
                case BrigadeType.DroneBrigade:
                    CurrentHealth += 5;
                    tempMovement += 25;
                    tempStrength += 10;
                    break;
                case BrigadeType.StormTrBrigade:
                    CurrentHealth += 5;
                    tempStrength += 5;
                    break;
            }
            double baseDamage = (tempStrength + tempMovement) * (CurrentIntellegence / 100.0);

            if (CurrentHealth < 25)
            {
                baseDamage *= 0.8;
            }
            else if (CurrentHealth >= 90)
            {
                baseDamage *= 1.2;
            }
            Points += 10;
            SelectedBrigade = BrigadeType.None;

            return baseDamage / 10.0;
        }

        public double TakeDamage(double incomingDamage)
        {
            if (incomingDamage <= 0)
            {
                return 0;
            }

            double reductionPercent = Math.Min(0.70, (CurrentDefence / 100.0) * 0.35);
            double actualDamage = Math.Max(1.0, incomingDamage * (1.0 - reductionPercent));

            CurrentHealth -= actualDamage;
            return actualDamage;
        }

        public double PreviewDamage(Entity target)
        {
              if (CurrentHealth <= 0)
                return 0;
            
            double tempStrength = CurrentStrength;
            double tempMovement = CurrentMovement;
            switch(SelectedBrigade)
            {
                case BrigadeType.TankBrigade:
                    CurrentHealth += 15;
                    tempStrength += 25;
                    break;
                case BrigadeType.PlaneBrigade:
                    CurrentHealth += 5;
                    tempMovement += 15;
                    tempStrength += 10;
                    break;    
                case BrigadeType.DroneBrigade:
                    CurrentHealth += 5;
                    tempMovement += 25;
                    tempStrength += 10;
                    break;
                case BrigadeType.StormTrBrigade:
                    CurrentHealth += 5;
                    tempStrength += 5;
                    break;
            }
            double baseDamage = (tempStrength + tempMovement) * (CurrentIntellegence / 100.0);

            if (CurrentHealth < 25)
            {
                baseDamage *= 0.8;
            }
            else if (CurrentHealth >= 90)
            {
                baseDamage *= 1.2;
            }
            Points += 10;
            SelectedBrigade = BrigadeType.None;

            double rawDamage = baseDamage / 10.0;

            double reductionPercent = Math.Min(0.70, (target.CurrentDefence / 100.0) * 0.35);
            double finalDamage = Math.Max(1.0, rawDamage * (1.0 - reductionPercent));

            return Math.Round(finalDamage, 1);
        }

        public void PrepareForBattle(int startPoints = 25)
        {
            CurrentHealth = MaxHealth;
            Points = startPoints;
            SelectedBrigade = BrigadeType.None;
        }
    }
}