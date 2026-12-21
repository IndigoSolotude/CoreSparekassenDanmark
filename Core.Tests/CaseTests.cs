using Core.Models;

namespace Core.Tests;

[TestClass]
public class CaseTests
{
	[TestMethod]
	public void IsOverdue_FristErOverskredetOgSagenErIkkeAfsluttet_ReturnererTrue()
	{
		// Arrange: En sag med en frist
		Case testCase = new Case(1, 1, 1, "Test", "Beskrivelse", "Noter", DateTime.Today.AddDays(-10), null, "Pending", null, DateTime.Today.AddDays(-1));

		// Act: Spørger om sagen er overskredet
		bool result = testCase.IsOverdue;

		// Assert: Vi forventer, at svaret er #true
		Assert.IsTrue(result);
	}


	[TestMethod]
	public void IsOverdue_FristErOverskredetMenSagenErAfsluttet_ReturnererFalse()
	{
		// Arrange: En sag med en frist, der var i går, men status Completed
		Case testCase = new Case(1, 1, 1, "Test", "Beskrivelse", "Noter", DateTime.Today.AddDays(-10), null, "Completed", null, DateTime.Today.AddDays(-1));

		// Act: Spørger om sagen er overskredet
		bool result = testCase.IsOverdue;

		// Assert: Vi forventer, at svaret er false, fordi en afsluttet sag aldrig burde være overskredet
		Assert.IsFalse(result);
	}


	[TestMethod]
	public void IsOverdue_SagenHarIngenFrist_ReturnererFalse()
	{
		// Arrange: En sag uden frist 
		Case testCase = new Case(1, 1, 1, "Test", "Beskrivelse", "Noter", DateTime.Today.AddDays(-10), null, "Pending", null, null);

		// Act: Spørger om sagen er overskredet
		bool result = testCase.IsOverdue;

		// Assert: Vi forventer false, fordi der ikke er en frist at overskride
		Assert.IsFalse(result);
	}
}