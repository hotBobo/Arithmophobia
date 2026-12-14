using System.Collections.Generic;
public enum ItemType { Passive, Active } // Will add Active if have more time

public class Shop
{
    public List<ShopItem> Items;
}

// Abstract Item class (Nesty would be proud)
public abstract class ShopItem
{
    public abstract string Name  { get; }
    public abstract ItemType Type { get; }
    public abstract decimal Cost { get; }
    // Does the Upgrade
    public abstract void Apply(RunState run);
    // Can you buy it now (eg. If you remove a number in shop, 
    // could not remove it again if now it has weight of 0)
    public virtual bool CanApply(RunState run) => true;
    // Can it be generated
    public virtual bool IsAvailable(RunState run) => true;
}
// Actual Items
public class OperandSlot : ShopItem
{
    public override string Name => "Operand Slot";
    public override ItemType Type => ItemType.Passive;
    public override decimal Cost => 0.40m;
    public override void Apply(RunState run) => run.CurrentHand.AddOperandSlot();
}
public class OperatorSlot : ShopItem
{
    public override string Name => "Operator Slot";
    public override ItemType Type => ItemType.Passive;
    public override decimal Cost => 0.40m;
    public override void Apply(RunState run) => run.CurrentHand.AddOperatorSlot();
}
public class RemoveOperand : ShopItem
{
    public RemoveOperand(RunState run)
    {
        List<Token> possibleNumbers = new List<Token>();
        foreach (WeightedEntry entry in run.CurrentHand.operandPool.weightedKeys)
        {
            if (entry.Weight > 0)
                possibleNumbers.Add(entry.EntryToken);
        }
        int count = possibleNumbers.Count;
        if (count != 0)
        {
            Operand = possibleNumbers[run.Rng.Next(count)];
            hasTarget = true;
        }
        else hasTarget = false;
    }
    public override string Name => "Remove Number: " + Operand;
    public override ItemType Type => ItemType.Passive;
    public override decimal Cost => 0.40m;
    public override void Apply(RunState run) => run.CurrentHand.operandPool.AddKey(Operand, -1);
    public override bool CanApply(RunState run) => run.CurrentHand.operandPool.GetWeight(Operand) != 0;
    public override bool IsAvailable(RunState run) => hasTarget;
    public readonly Token Operand;
    private bool hasTarget;
}