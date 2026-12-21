using Core.Models;

namespace Core.Tests;

[TestClass]
public class TransactionTests
{
	[TestMethod]
	public void ValidateTransaction_SaldoenErForLille_ReturnererFalse()
	{
		// Arrange: En konto med 100 kr. og en overførsel på 500 kr
		Account debitAccount = new Account(1, 1, "1234567890", "1234", "Lønkonto", 100m, AccountStatus.Open);
		Transaction transaction = new Transaction(1, 1, 1, 2, TransactionType.StandardTransfer, DateTime.Today, 500m, "Test");

		// Act: Tjekker om overførslen kan gennemføres
		bool result = transaction.ValidateTransaction(debitAccount);

		// Assert: Vi forventer false fordi der ikke er nok penge på saldoen
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void ValidateTransaction_AltErIOrden_ReturnererTrue()
	{
		// Arrange: En konto med 1000 kr. og en overførsel på 500 kr
		Account debitAccount = new Account(1, 1, "1234567890", "1234", "Lønkonto", 1000m, AccountStatus.Open);
		Transaction transaction = new Transaction(1, 1, 1, 2, TransactionType.StandardTransfer, DateTime.Today, 500m, "Test");

		// Act: Tjekker om overførslen kan gennemføres
		bool result = transaction.ValidateTransaction(debitAccount);

		// Assert: Vi forventer true, fordi alle reglerne er opfyldt
		Assert.IsTrue(result);
	}
}