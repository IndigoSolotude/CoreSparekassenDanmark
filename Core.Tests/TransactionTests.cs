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

		// Assert: Vi forventer true fordi vores validates burde være korrekte
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void ValidateTransaction_BeloebetErNul_ReturnererFalse()
	{
		// Arrange: En konto med 1000 kr. og en overførsel på 0 kr
		Account debitAccount = new Account(1, 1, "1234567890", "1234", "Lønkonto", 1000m, AccountStatus.Open);
		Transaction transaction = new Transaction(1, 1, 1, 2, TransactionType.StandardTransfer, DateTime.Today, 0m, "Test");

		// Act: Tjekker om overførslen kan gennemføres
		bool result = transaction.ValidateTransaction(debitAccount);

		// Assert: Vi forventer false fordi beløbet skal være større end 0
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void ValidateTransaction_SammeKontoSomAfsenderOgModtager_ReturnererFalse()
	{
		// Arrange: En overførsel fra konto 1 til konto 1
		Account debitAccount = new Account(1, 1, "1234567890", "1234", "Lønkonto", 1000m, AccountStatus.Open);
		Transaction transaction = new Transaction(1, 1, 1, 1, TransactionType.StandardTransfer, DateTime.Today, 500m, "Test");

		// Act: Tjekker om overførslen kan gennemføres
		bool result = transaction.ValidateTransaction(debitAccount);

		// Assert: Vi forventer false fordi man ikke kan overføre til sin egen konto (Var det som vores Interviewperson snakkede om)
		Assert.IsFalse(result);
	}

	[TestMethod]
	public void ValidateTransaction_AfsenderkontoenPasserIkke_ReturnererFalse()
	{
		// Arrange: Overførslen skal trækkes fra konto 1
		Account debitAccount = new Account(5, 1, "1234567890", "1234", "Lønkonto", 1000m, AccountStatus.Open);
		Transaction transaction = new Transaction(1, 1, 1, 2, TransactionType.StandardTransfer, DateTime.Today, 500m, "Test");

		// Act: Tjekker om overførslen kan gennemføres
		bool result = transaction.ValidateTransaction(debitAccount);

		// Assert: Vi forventer false   fordi kontoen ikke er den overførslen trækker fra
		Assert.IsFalse(result);
	}
}
