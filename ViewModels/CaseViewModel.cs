using System;
// using System.Collections.ObjectModel; // TODO: FollowUpEvent
using System.Windows.Input;
using Core.Commands;
using Core.Models;
using Core.Repositories;

namespace Core.ViewModels
{
    public class CaseViewModel : ViewModelBase
    {
        // Repository-interfaces.
        private readonly ICustomerRepository _customerRepository;

        // TODO: FollowUpEvent - Repository.
        // private readonly IFollowUpEventRepository _followUpEventRepository;


        // Den sag og kunde, der bliver vist.
        public Case Case { get; }
        public Customer Customer { get; }


        // TODO: FollowUpEvent - Liste over sagens opfølgningshændelser.
        /*
        public ObservableCollection<FollowUpEvent>
            FollowUpEventList { get; }
        */


        // TODO: FollowUpEvent - Den valgte opfølgningshændelse.
        /*
        private FollowUpEvent? _selectedFollowUpEvent;

        public FollowUpEvent? SelectedFollowUpEvent
        {
            get => _selectedFollowUpEvent;
            private set
            {
                _selectedFollowUpEvent = value;
                OnPropertyChanged();
            }
        }
        */


        // TODO: FollowUpEvent - Bestemmer, om pop-up'en er synlig.
        /*
        private bool _isFollowUpEventVisible;

        public bool IsFollowUpEventVisible
        {
            get => _isFollowUpEventVisible;
            private set
            {
                _isFollowUpEventVisible = value;
                OnPropertyChanged();
            }
        }
        */


        // Commands.

        // TODO: FollowUpEvent - Commands til pop-up.
        // public ICommand OpenFollowUpEventCommand { get; }
        // public ICommand CloseFollowUpEventCommand { get; }

        public ICommand BackCommand { get; }


        // Event til navigation.
        public event EventHandler? BackRequested;


        // Constructor.
        public CaseViewModel(
            Case customerCase,
            // IFollowUpEventRepository followUpEventRepository,
            ICustomerRepository customerRepository)
        {
            // Gemmer den sag, som skal vises.
            Case = customerCase
                ?? throw new ArgumentNullException(nameof(customerCase));


            // TODO: FollowUpEvent - Initialisering af repository.
            /*
            _followUpEventRepository = followUpEventRepository
                ?? throw new ArgumentNullException(
                    nameof(followUpEventRepository));
            */


            // Initialiserer customerRepository.
            _customerRepository = customerRepository
                ?? throw new ArgumentNullException(
                    nameof(customerRepository));


            // Finder den kunde, som sagen tilhører.
            Customer = _customerRepository.GetById(
                Case.AssignedCustomerId)
                ?? throw new InvalidOperationException(
                    "Sagens kunde blev ikke fundet.");


            // TODO: FollowUpEvent - Henter sagens opfølgningshændelser.
            /*
            FollowUpEventList =
                new ObservableCollection<FollowUpEvent>(
                    _followUpEventRepository.GetByCaseId(
                        Case.CaseId));
            */


            // TODO: FollowUpEvent - Åbner den valgte hændelse.
            /*
            OpenFollowUpEventCommand = new RelayCommand(parameter =>
            {
                if (parameter is FollowUpEvent followUpEvent
                    && FollowUpEventList.Contains(followUpEvent))
                {
                    ExecuteOpenFollowUpEvent(followUpEvent);
                }
            },
            parameter => parameter is FollowUpEvent followUpEvent
                && FollowUpEventList.Contains(followUpEvent));
            */


            // TODO: FollowUpEvent - Lukker pop-up'en.
            /*
            CloseFollowUpEventCommand =
                new RelayCommand(_ => ExecuteCloseFollowUpEvent());
            */


            // Går tilbage til forrige skærm.
            BackCommand =
                new RelayCommand(_ => ExecuteBack());
        }


        // TODO: FollowUpEvent - Åbner opfølgningshændelsen.
        /*
        private void ExecuteOpenFollowUpEvent(
            FollowUpEvent followUpEvent)
        {
            // Gemmer den valgte hændelse.
            SelectedFollowUpEvent = followUpEvent;

            // Gør pop-up'en synlig.
            IsFollowUpEventVisible = true;
        }
        */


        // TODO: FollowUpEvent - Lukker opfølgningshændelsen.
        /*
        private void ExecuteCloseFollowUpEvent()
        {
            // Skjuler pop-up'en.
            IsFollowUpEventVisible = false;

            // Fjerner den valgte hændelse.
            SelectedFollowUpEvent = null;
        }
        */


        // Navigerer tilbage til forrige skærm.
        private void ExecuteBack()
        {
            // TODO: FollowUpEvent - Lukker eventuel åben pop-up.
            // ExecuteCloseFollowUpEvent();

            // MainViewModel håndterer navigationen.
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
