using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
    public class CreateCaseViewModel : ViewModelBase
    {
        // Repository-interfaces.
        private readonly ICaseRepository _caseRepository;
        private readonly ICustomerRepository _customerRepository;

        // Medarbejderen, der opretter sagen.
        private readonly Employee _creator;


        // Teksten i kundesøgningen.
        private string _customerSearchText = string.Empty;

        public string CustomerSearchText
        {
            get => _customerSearchText;
            set
            {
                _customerSearchText = value;
                OnPropertyChanged();
            }
        }


        // Den kunde, sagen oprettes for.
        private Customer? _selectedCustomer;

        public Customer? SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
            }
        }


        // Valgmuligheder for sagstype.
        // TODO: Afstem sagstyperne med gruppen/use casen.
        public List<string> CaseTypeList { get; } = new List<string>
        {
            "Lån",
            "Bolig",
            "Investering",
            "Pension",
            "Kundeservice",
            "Andet"
        };

        private string _selectedCaseType = string.Empty;

        public string SelectedCaseType
        {
            get => _selectedCaseType;
            set
            {
                _selectedCaseType = value;
                OnPropertyChanged();
            }
        }


        // Sagens tekstfelter.
        private string _caseName = string.Empty;

        public string CaseName
        {
            get => _caseName;
            set
            {
                _caseName = value;
                OnPropertyChanged();
            }
        }

        private string _caseDescription = string.Empty;

        public string CaseDescription
        {
            get => _caseDescription;
            set
            {
                _caseDescription = value;
                OnPropertyChanged();
            }
        }

        private string _notes = string.Empty;

        public string Notes
        {
            get => _notes;
            set
            {
                _notes = value;
                OnPropertyChanged();
            }
        }


        // Valgmuligheder for ansvarlig afdeling
        // (navnene på enumerationen AssignedDepartment i modellen).
        public List<string> DepartmentList { get; } =
            Enum.GetNames<AssignedDepartment>().ToList();

        private string _selectedDepartment = string.Empty;

        public string SelectedDepartment
        {
            get => _selectedDepartment;
            set
            {
                _selectedDepartment = value;
                OnPropertyChanged();

                // Knapteksten afhænger af den valgte afdeling.
                SendButtonText = string.IsNullOrWhiteSpace(value)
                    ? "Send til afdeling"
                    : $"Send til {value}";
            }
        }


        // Fristen for sagen.
        private DateTime _dueDate;

        public DateTime DueDate
        {
            get => _dueDate;
            set
            {
                _dueDate = value;
                OnPropertyChanged();
            }
        }


        // Oprettelsesdato. Sættes af programmet.
        public DateTime CreatedDate { get; }


        // Teksten på send-knappen.
        private string _sendButtonText = "Send til afdeling";

        public string SendButtonText
        {
            get => _sendButtonText;
            set
            {
                _sendButtonText = value;
                OnPropertyChanged();
            }
        }


        // Den oprettede sag, som vises på kvitteringen.
        private Case? _createdCase;

        public Case? CreatedCase
        {
            get => _createdCase;
            set
            {
                _createdCase = value;
                OnPropertyChanged();
            }
        }


        // Bestemmer, om kvitteringen er synlig.
        private bool _isReceiptVisible;

        public bool IsReceiptVisible
        {
            get => _isReceiptVisible;
            set
            {
                _isReceiptVisible = value;
                OnPropertyChanged();
            }
        }


        // Commands.
        public ICommand SearchCustomerCommand { get; }
        public ICommand SendToTaskOverviewCommand { get; }
        public ICommand SendToDepartmentCommand { get; }
        public ICommand CloseReceiptCommand { get; }
        public ICommand GoToDashboardCommand { get; }


        // Event til navigation.
        public event EventHandler? DashboardRequested;


        // Constructor.
        // customer er null, når man kommer fra opgaveoversigten,
        // og udfyldt, når man kommer fra "Kundens sager".
        public CreateCaseViewModel(
            ICaseRepository caseRepository,
            ICustomerRepository customerRepository,
            Employee creator,
            Customer? customer)
        {
            _caseRepository = caseRepository
                ?? throw new ArgumentNullException(nameof(caseRepository));

            _customerRepository = customerRepository
                ?? throw new ArgumentNullException(
                    nameof(customerRepository));

            _creator = creator
                ?? throw new ArgumentNullException(nameof(creator));


            // Forudfylder kunden, hvis den er givet med.
            SelectedCustomer = customer;


            // Datoer sættes af programmet.
            CreatedDate = DateTime.Now;
            DueDate = DateTime.Today.AddDays(14);


            // Søger efter kunden.
            SearchCustomerCommand = new RelayCommand(
                _ => ExecuteSearchCustomer(),
                _ => !string.IsNullOrWhiteSpace(CustomerSearchText));


            // Sender sagen til opgaveoversigten.
            SendToTaskOverviewCommand = new RelayCommand(
                _ => ExecuteSendToTaskOverview(),
                _ => CanSendCase());


            // Sender sagen til den valgte afdeling.
            SendToDepartmentCommand = new RelayCommand(
                _ => ExecuteSendToDepartment(),
                _ => CanSendCase()
                    && !string.IsNullOrWhiteSpace(SelectedDepartment));


            // Kvitteringens knapper.
            CloseReceiptCommand =
                new RelayCommand(_ => ExecuteCloseReceipt());

            GoToDashboardCommand =
                new RelayCommand(_ => ExecuteGoToDashboard());
        }


        // Søger efter kunden med CustomerSearchText.
        private void ExecuteSearchCustomer()
        {
            List<Customer> result =
                _customerRepository.Search(CustomerSearchText);

            // Tager den første kunde, der matcher søgningen.
            SelectedCustomer = result.FirstOrDefault();
        }


        // Opretter sagen og sender den til opgaveoversigten.
        private void ExecuteSendToTaskOverview()
        {
            // TODO: Åbent punkt i notatet - skal afdelingen
            // gemmes, når sagen sendes til opgaveoversigten?
            SaveCase(assignedDepartment: null);
        }


        // Opretter sagen og sender den til den valgte afdeling.
        private void ExecuteSendToDepartment()
        {
            SaveCase(assignedDepartment: SelectedDepartment);
        }


        // Skjuler kvitteringen.
        private void ExecuteCloseReceipt()
        {
            IsReceiptVisible = false;
        }


        // MainViewModel viser dashboardet.
        private void ExecuteGoToDashboard()
        {
            DashboardRequested?.Invoke(this, EventArgs.Empty);
        }


        // Fælles hjælpemetode for de to send-knapper,
        // så koden til at oprette sagen kun står ét sted.
        private void SaveCase(string? assignedDepartment)
        {
            if (SelectedCustomer == null)
            {
                return;
            }

            // Omsætter den valgte afdeling (tekst) til enum'en.
            AssignedDepartment? department = null;

            if (assignedDepartment != null
                && Enum.TryParse(assignedDepartment,
                    out AssignedDepartment parsedDepartment))
            {
                department = parsedDepartment;
            }

            // Opretter sagen ud fra felterne.
            // CaseId er 0 her; databasen (IDENTITY) vælger det rigtige id.
            Case newCase = new Case(
                0,
                SelectedCustomer.CustomerId,
                _creator.EmployeeId,
                SelectedCaseType,
                CaseName,
                CaseDescription,
                Notes,
                CreatedDate,
                null,
                "New",
                department,
                DueDate);

            // Gemmer sagen i databasen (INSERT).
            _caseRepository.Add(newCase);

            // Viser kvitteringen.
            CreatedCase = newCase;
            IsReceiptVisible = true;
        }


        // Sagen kan kun sendes, når de krævede felter er udfyldt
        // (CustomerId, CaseType og Name er NOT NULL i databasen).
        private bool CanSendCase()
        {
            return SelectedCustomer != null
                && !string.IsNullOrWhiteSpace(SelectedCaseType)
                && !string.IsNullOrWhiteSpace(CaseName);
        }
    }
}
