using System.Collections.Generic;
public enum ItemType { Passive, Active } // Will add Active if have more time

public class Shop
{
    // Catalogue to make items (factory)
    // In goes RunState, Out comes ShopItem
    private readonly List<System.Func<RunState, ShopItem>> catalog = new List<System.Func<RunState, ShopItem>>
    {
        run => new OperandSlot(),
        run => new OperatorSlot(),
        run => new RemoveOperand(run),
        run => new RemoveOperator(run),
        run => new AddMaxTokens(),
        run => new AddMaxDigits(),
    };
    public List<ShopItem> Items { get; private set; } = new List<ShopItem>();

    // Randomly stocks Items with count items
    // True if fully restocked, false otherwise
    public bool Restock(RunState run, int count)
    {
        Items.Clear();

        // Shuffled copy of catalog
        List<System.Func<RunState, ShopItem>> order = new List<System.Func<RunState, ShopItem>>(catalog);
        for (int i = order.Count - 1; i > 0; --i)
        {
            int j = run.Rng.Next(i+1); // Random item from catalog
            (order[i], order[j]) = (order[j], order[i]); // Swaps with i
        }

        // Actually stocks available items
        foreach (var make in order)
        {
            if (Items.Count >= count) break; // We done
            ShopItem item = make(run); // Create an item
            if (item.IsAvailable(run)) Items.Add(item); // If said item IsAvailable then we good
        }
        if (Items.Count != count) return false;
        return true;
    }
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
        List<Token> possibleOperands = new List<Token>();
        foreach (WeightedEntry entry in run.CurrentHand.operandPool.weightedKeys)
        {
            if (entry.Weight > 0)
                possibleOperands.Add(entry.EntryToken);
        }
        int count = possibleOperands.Count;
        if (count != 0)
        {
            Operand = possibleOperands[run.Rng.Next(count)];
            hasTarget = true;
        }
        else hasTarget = false;
    }
    public override string Name => "Remove Operand: " + Operand.Symbol;
    public override ItemType Type => ItemType.Passive;
    public override decimal Cost => 0.20m;
    public override void Apply(RunState run) => run.CurrentHand.operandPool.AddKey(Operand, -1);
    public override bool CanApply(RunState run) => run.CurrentHand.operandPool.GetWeight(Operand) != 0;
    public override bool IsAvailable(RunState run) => hasTarget;
    public readonly Token Operand;
    private readonly bool hasTarget;
}
public class RemoveOperator : ShopItem
{
    public RemoveOperator(RunState run)
    {
        List<Token> possibleOperators = new List<Token>();
        foreach (WeightedEntry entry in run.CurrentHand.operatorPool.weightedKeys)
        {
            if (entry.Weight > 0)
                possibleOperators.Add(entry.EntryToken);
        }
        int count = possibleOperators.Count;
        if (count != 0)
        {
            Operator = possibleOperators[run.Rng.Next(count)];
            hasTarget = true;
        }
        else hasTarget = false;
    }
    public override string Name => "Remove Operator: " + Operator.Symbol;
    public override ItemType Type => ItemType.Passive;
    public override decimal Cost => 0.30m;
    public override void Apply(RunState run) => run.CurrentHand.operatorPool.AddKey(Operator, -1);
    public override bool CanApply(RunState run) => run.CurrentHand.operatorPool.GetWeight(Operator) != 0;
    public override bool IsAvailable(RunState run) => hasTarget;
    public readonly Token Operator;
    private readonly bool hasTarget;
}
public class AddMaxTokens : ShopItem
{
    public override string Name => "+1 MaxToken";
    public override ItemType Type => ItemType.Passive;
    public override decimal Cost => 0.50m;
    public override void Apply(RunState run) => run.RoundRules.IncrementMaxTokens();
    public override bool IsAvailable(RunState run) => run.RoundRules.MaxTokens < HardMaxTokens;
    private const int HardMaxTokens = 9;
}
public class AddMaxDigits : ShopItem
{
    public override string Name => "+1 MaxDigit";
    public override ItemType Type => ItemType.Passive;
    public override decimal Cost => 0.50m;
    public override void Apply(RunState run) => run.RoundRules.IncrementMaxDigits();
    public override bool IsAvailable(RunState run) => run.RoundRules.MaxTokens < HardMaxDigits;
    private const int HardMaxDigits = 6;
}
