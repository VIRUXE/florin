using Florin.Core.Entities;
using Xunit;

namespace Florin.Core.Tests;

public class AccountTests
{
    [Fact]
    public void Account_Can_Hold_Child_Accounts()
    {
        var parent = new Account { Name = "Assets" };
        var checking = new Account { Name = "Checking", ParentAccount = parent };
        parent.ChildAccounts.Add(checking);

        Assert.Single(parent.ChildAccounts);
        Assert.Equal("Assets", checking.ParentAccount!.Name);
    }

    [Fact]
    public void Category_Is_An_Account_Subtype()
    {
        // Mirrors the recovered CoreData inheritance: Category : Account.
        var category = new Category { Name = "Groceries", TaxCode = "SCH-C" };
        Assert.IsAssignableFrom<Account>(category);
    }

    [Fact]
    public void Money_Fields_Are_Decimal()
    {
        var tx = new Transaction { UnbalancedAmount = 19.99m };
        Assert.Equal(19.99m, tx.UnbalancedAmount);
    }
}
