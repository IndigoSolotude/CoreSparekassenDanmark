using Core.Repositories;

namespace Core.ViewModels
{
	public class MainViewModel : ViewModelBase
	{
		private readonly ICustomerRepository _customerRepository;
		private readonly IAccountRepository _accountRepository;
		private readonly ITransactionRepository _transactionRepository;
		private readonly ICaseRepository _caseRepository;
		private readonly IFollowUpEventRepository _followUpEventRepository;
		private readonly IFixedTransferRepository _fixedTransferRepository;
		private readonly IMeetingRepository _meetingRepository;
		private readonly INewsRepository _newsRepository;
		private readonly IInformationLibraryRepository _informationLibraryRepository;
		private readonly IEmployeeRepository _employeeRepository;


		public MainViewModel(
		   ICustomerRepository customerRepository,
		   IAccountRepository accountRepository,
		   ITransactionRepository transactionRepository,
		   ICaseRepository caseRepository,
		   IFollowUpEventRepository followUpEventRepository,
		   IFixedTransferRepository fixedTransferRepository,
		   IMeetingRepository meetingRepository,
		   INewsRepository newsRepository,
		   IInformationLibraryRepository informationLibraryRepository,
		   IEmployeeRepository employeeRepository)
		{
			_customerRepository = customerRepository;
			_accountRepository = accountRepository;
			_transactionRepository = transactionRepository;
			_caseRepository = caseRepository;
			_followUpEventRepository = followUpEventRepository;
			_fixedTransferRepository = fixedTransferRepository;
			_meetingRepository = meetingRepository;
			_newsRepository = newsRepository;
			_informationLibraryRepository = informationLibraryRepository;
			_employeeRepository = employeeRepository;
		}


	}
}