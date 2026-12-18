using System;

namespace MilitaryShut.Core.Entities
{
    /// <summary>
    /// Пока не понятно чи реалізовувати систему очок,
    /// і я хз чи міняти систему роботи браг порівняно з минулою грою
    /// </summary>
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

        //Незнаю чи залишатимемо ми систему очок, але додам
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
    }
}