using NUnit.Framework;

public class KeyHandTest
{
    [Test]
    public void NewHand_FillsEverySlotWithTheRightKind()
    {
        var hand = new KeyHand(new System.Random(1));

        for (int i = 0; i < hand.operandHandSize; ++i)
        {
            Assert.AreEqual(TokenType.Number, hand.GetOperand(i).Type);
            Assert.IsFalse(hand.IsOperandSpent(i));
        }
        for (int i = 0; i < hand.operatorHandSize; ++i)
        {
            Assert.AreEqual(TokenType.Operator, hand.GetOperator(i).Type);
            Assert.IsFalse(hand.IsOperatorSpent(i));
        }
    }

    [Test]
    public void SameSeed_GivesSameHand()
    {
        var a = new KeyHand(new System.Random(5));
        var b = new KeyHand(new System.Random(5));

        for (int i = 0; i < a.operandHandSize; ++i)
            Assert.AreEqual(a.GetOperand(i), b.GetOperand(i));
        for (int i = 0; i < a.operatorHandSize; ++i)
            Assert.AreEqual(a.GetOperator(i), b.GetOperator(i));
    }

    [Test]
    public void SpendOperand_MarksOnlyThatSlot()
    {
        var hand = new KeyHand(new System.Random(1));

        hand.SpendOperand(2);

        for (int i = 0; i < hand.operandHandSize; ++i)
            Assert.AreEqual(i == 2, hand.IsOperandSpent(i));
        for (int i = 0; i < hand.operatorHandSize; ++i)
            Assert.IsFalse(hand.IsOperatorSpent(i));
    }

    [Test]
    public void SpendOperator_MarksOnlyThatSlot()
    {
        var hand = new KeyHand(new System.Random(1));

        hand.SpendOperator(1);

        for (int i = 0; i < hand.operatorHandSize; ++i)
            Assert.AreEqual(i == 1, hand.IsOperatorSpent(i));
        for (int i = 0; i < hand.operandHandSize; ++i)
            Assert.IsFalse(hand.IsOperandSpent(i));
    }

    [Test]
    public void Refresh_ClearsSpentFlags()
    {
        var hand = new KeyHand(new System.Random(1));
        hand.SpendOperand(0);
        hand.SpendOperand(3);
        hand.SpendOperator(1);

        hand.Refresh();

        for (int i = 0; i < hand.operandHandSize; ++i)
            Assert.IsFalse(hand.IsOperandSpent(i));
        for (int i = 0; i < hand.operatorHandSize; ++i)
            Assert.IsFalse(hand.IsOperatorSpent(i));
    }

    [Test]
    public void Refresh_LeavesUnspentKeysUnchanged()
    {
        var hand = new KeyHand(new System.Random(1));
        Token[] operands = new Token[hand.operandHandSize];
        Token[] operators = new Token[hand.operatorHandSize];
        for (int i = 0; i < operands.Length; ++i) operands[i] = hand.GetOperand(i);
        for (int i = 0; i < operators.Length; ++i) operators[i] = hand.GetOperator(i);

        hand.SpendOperand(3);
        hand.SpendOperator(0);
        hand.Refresh();

        for (int i = 0; i < operands.Length; ++i)
            if (i != 3) Assert.AreEqual(operands[i], hand.GetOperand(i));
        for (int i = 0; i < operators.Length; ++i)
            if (i != 0) Assert.AreEqual(operators[i], hand.GetOperator(i));
    }

    [Test]
    public void Refresh_KeepsKeyKinds()
    {
        var hand = new KeyHand(new System.Random(1));
        for (int i = 0; i < hand.operandHandSize; ++i) hand.SpendOperand(i);
        for (int i = 0; i < hand.operatorHandSize; ++i) hand.SpendOperator(i);

        hand.Refresh();

        for (int i = 0; i < hand.operandHandSize; ++i)
            Assert.AreEqual(TokenType.Number, hand.GetOperand(i).Type);
        for (int i = 0; i < hand.operatorHandSize; ++i)
            Assert.AreEqual(TokenType.Operator, hand.GetOperator(i).Type);
    }

    [Test]
    public void UnspendAll_RestoresKeysWithoutRedrawing()
    {
        var hand = new KeyHand(new System.Random(1));
        Token[] operands = new Token[hand.operandHandSize];
        Token[] operators = new Token[hand.operatorHandSize];
        for (int i = 0; i < operands.Length; ++i) operands[i] = hand.GetOperand(i);
        for (int i = 0; i < operators.Length; ++i) operators[i] = hand.GetOperator(i);
        hand.SpendOperand(1);
        hand.SpendOperand(4);
        hand.SpendOperator(0);

        hand.UnspendAll();
        hand.Refresh(); // Nothing is spent, so this must change nothing.

        for (int i = 0; i < operands.Length; ++i)
        {
            Assert.IsFalse(hand.IsOperandSpent(i));
            Assert.AreEqual(operands[i], hand.GetOperand(i));
        }
        for (int i = 0; i < operators.Length; ++i)
        {
            Assert.IsFalse(hand.IsOperatorSpent(i));
            Assert.AreEqual(operators[i], hand.GetOperator(i));
        }
    }

    [Test]
    public void IdenticalKeysInTwoSlots_AreSpentIndependently()
    {
        // Search fixed seeds for a hand where both operator slots hold the same key.
        // The seeds are fixed, so the result is the same every run.
        KeyHand hand = null;
        for (int seed = 0; seed < 1000 && hand == null; ++seed)
        {
            var candidate = new KeyHand(new System.Random(seed));
            if (candidate.GetOperator(0) == candidate.GetOperator(1))
                hand = candidate;
        }
        Assert.IsNotNull(hand, "No seed produced two identical operator keys.");

        hand.SpendOperator(0);

        Assert.IsTrue(hand.IsOperatorSpent(0));
        Assert.IsFalse(hand.IsOperatorSpent(1));
    }
}
