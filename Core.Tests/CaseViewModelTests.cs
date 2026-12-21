using Core.Models;
using Core.Repositories;
using Core.ViewModels;

namespace Core.Tests;

// En falsk repository, så vi kan teste uden database. Metoderne bruges ikke i disse tests
public class FakeCaseRepository : ICaseRepository
{
	public void Add(Case entity) { }
	public Case? GetById(int id) { return null; }
	public List<Case> GetAll() { return new List<Case>(); }
	public void Update(Case entity) { }
	public List<Case> GetByCustomerId(int customerId) { return new List<Case>(); }
}

[TestClass]
public class CaseViewModelTests
{
	[TestMethod]
	public void CanEdit_BrugerenErTrainee_ReturnererFalse()
	{
		// Arrange: En sag, en kunde og et falsk repository. isTrainee er true
		Case testCase = new Case(1, 1, 1, "Test", "Beskrivelse", "Noter", DateTime.Today, null, "New", null, null);
		Customer customer = new Customer(1, 1, "Test", "Kunde", "test@test.dk", CustomerStatus.Active, "0101010000", "12345678", "Testvej 1", "2100", "København", DateTime.Today, false);

		// Act: Opretter ViewModel for vores Trainee
		CaseViewModel viewModel = new CaseViewModel(testCase, customer, null, new FakeCaseRepository(), true);

		// Assert: Praktikanter må ikke redigere
		Assert.IsFalse(viewModel.CanEdit);
	}

	[TestMethod]
	public void CanEdit_BrugerenErIkkeTrainee_ReturnererTrue()
	{
		// Arrange: Samme som før, men isTrainee er false
		Case testCase = new Case(1, 1, 1, "Test", "Beskrivelse", "Noter", DateTime.Today, null, "New", null, null);
		Customer customer = new Customer(1, 1, "Test", "Kunde", "test@test.dk", CustomerStatus.Active, "0101010000", "12345678", "Testvej 1", "2100", "København", DateTime.Today, false);

		// Act: Opretter ViewModel for en rådgiver
		CaseViewModel viewModel = new CaseViewModel(testCase, customer, null, new FakeCaseRepository(), false);

		// Assert: Rådgivere må redigere
		Assert.IsTrue(viewModel.CanEdit);
	}
}