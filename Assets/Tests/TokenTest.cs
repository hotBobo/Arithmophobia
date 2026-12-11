using NUnit.Framework;

public class TokenTest
{
    [Test]
    public void SameNumber_IsEqual()
    {
        Token a = Token.CreateNumber(2);
        Token b = Token.CreateNumber(2);

        Assert.IsTrue(a == b);
        Assert.IsFalse(a != b);
        Assert.IsTrue(a.Equals(b));
    }

    [Test]
    public void DifferentNumbers_AreNotEqual()
    {
        Assert.IsTrue(Token.CreateNumber(2) != Token.CreateNumber(3));
        Assert.IsFalse(Token.CreateNumber(2) == Token.CreateNumber(3));
    }

    [Test]
    public void SameOperator_IsEqual()
    {
        Assert.IsTrue(Token.CreateOperator("+") == Token.CreateOperator("+"));
    }

    [Test]
    public void DifferentOperators_AreNotEqual()
    {
        Assert.IsTrue(Token.CreateOperator("+") != Token.CreateOperator("-"));
    }

    [Test]
    public void SameSymbolButDifferentType_IsNotEqual()
    {
        Token number = new Token(TokenType.Number, 0, "+");
        Token op = Token.CreateOperator("+");

        Assert.IsTrue(number != op);
    }

    [Test]
    public void LeftAndRightParens_AreNotEqual()
    {
        Assert.IsTrue(Token.CreateLeftParen() != Token.CreateRightParen());
        Assert.IsTrue(Token.CreateLeftParen() == Token.CreateLeftParen());
    }

    [Test]
    public void Ans_EqualsAns()
    {
        Assert.IsTrue(Token.CreateAns() == Token.CreateAns());
    }

    [Test]
    public void ValueIsIgnored_WhenTypeAndSymbolMatch()
    {
        // Documents the decision: equality uses Type and Symbol only.
        Token a = new Token(TokenType.Number, 1, "x");
        Token b = new Token(TokenType.Number, 2, "x");

        Assert.IsTrue(a == b);
    }

    [Test]
    public void EqualTokens_HaveSameHashCode()
    {
        Assert.AreEqual(Token.CreateNumber(7).GetHashCode(), Token.CreateNumber(7).GetHashCode());
        Assert.AreEqual(Token.CreateOperator("*").GetHashCode(), Token.CreateOperator("*").GetHashCode());
    }

    [Test]
    public void EqualsObject_OnlyMatchesTokens()
    {
        Token token = Token.CreateNumber(2);

        Assert.IsTrue(token.Equals((object)Token.CreateNumber(2)));
        Assert.IsFalse(token.Equals("2"));
        Assert.IsFalse(token.Equals(null));
    }

    [Test]
    public void DefaultTokens_CompareWithoutThrowing()
    {
        // A default Token has a null Symbol.
        Assert.IsTrue(default(Token) == default(Token));
        Assert.IsTrue(default(Token) != Token.CreateAns());
    }
}
