using System.Collections.Generic;

public class KeySlot
{
    public KeySlot(Token token)
    {
        KeyToken = token;
    }
    public void Spend()
    {
        IsSpent = true;
    }
    public void UnSpend()
    {
        IsSpent = false;
    }
    public void Replace(Token token)
    {
        IsSpent = false;
        KeyToken = token;
    }
    public Token KeyToken {get; private set;}
    public bool IsSpent {get; private set;} = false;
}

public class KeyHand
{
    public KeyHand(System.Random rng = null)
    {
        operatorPool = MathPool.CreateDefaultOperators(rng);
        operandPool = MathPool.CreateDefaultOperands(rng);
        operatorHand = new List<KeySlot>(OperatorHandSize);
        operandHand = new List<KeySlot>(OperandHandSize);
        
        for(int i = 0; i < OperatorHandSize; ++i)
            operatorHand.Add(new KeySlot(operatorPool.DrawKey()));
        for(int i = 0; i < OperandHandSize; ++i)
            operandHand.Add(new KeySlot(operandPool.DrawKey()));
    }
    public Token GetOperator(int slot)
    {
        return operatorHand[slot].KeyToken;
    }
    public Token GetOperand(int slot)
    {
        return operandHand[slot].KeyToken;
    }
    public void SpendOperator(int slot)
    {
        operatorHand[slot].Spend();
    }
    public void SpendOperand(int slot)
    {
        operandHand[slot].Spend();
    }
    public bool IsOperatorSpent(int slot)
    {
        return operatorHand[slot].IsSpent;
    }
    public bool IsOperandSpent(int slot)
    {
        return operandHand[slot].IsSpent;
    }    
    // Replace all spent keys with Random one from MathPool
    // If refreshAll true, then replaces all
    public void Refresh(bool refreshAll = false)
    {
        foreach(KeySlot key in operatorHand)
            if (refreshAll || key.IsSpent) key.Replace(operatorPool.DrawKey());
        foreach(KeySlot key in operandHand)
            if (refreshAll || key.IsSpent) key.Replace(operandPool.DrawKey());
    }
    // Unspends every key in both hands
    public void UnspendAll()
    {
        foreach(KeySlot key in operatorHand)
            key.UnSpend();
        foreach(KeySlot key in operandHand)
            key.UnSpend();
    }
    public void AddOperandSlot() 
    {
        ++OperandHandSize;
        operandHand.Add(new KeySlot(operandPool.DrawKey()));
    }
    public void AddOperatorSlot() 
    {
        ++OperatorHandSize;
        operatorHand.Add(new KeySlot(operatorPool.DrawKey()));
    }
    public int OperatorHandSize {get; private set;} = 2;
    public int OperandHandSize {get; private set;} = 6;
    private List<KeySlot> operatorHand;
    private List<KeySlot> operandHand;
    public MathPool operatorPool;
    public MathPool operandPool;
}
