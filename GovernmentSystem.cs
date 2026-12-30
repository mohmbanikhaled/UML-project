namespace GovernmentalDocumentsSystem;

public sealed class GovernmentSystem
{
    private readonly ConsoleUI _ui = new();
    private Citizen? _currentCitizen;
    private Administrator? _currentAdministrator;

    public void Run()
    {
        InitializeData();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Online Governmental Documents Issue System");
            Console.WriteLine("1. Login as ADMIN");
            Console.WriteLine("2. Login as CITIZEN");
            Console.WriteLine("3. Close Program");
            var choice = _ui.ReadChoice("Select option: ");

            switch (choice)
            {
                case 1:
                    if (Login(true)) RunUserMenu();
                    break;
                case 2:
                    if (Login(false)) RunUserMenu();
                    break;
                case 3:
                    return;
                default:
                    _ui.ShowMessage("Invalid option.");
                    break;
            }
        }
    }

    public void InitializeData()
    {
        JsonStorage.Initialize("citizens.json", new List<Citizen>
        {
            new("huda", "11", 150),
            new("zaid", "22", 90),
            new("salma", "33", 200),
            new("majed", "44", 120)
        });

        JsonStorage.Initialize("documents.json", new List<Document>
        {
            new("G1", "Birth Certificate", "Civil Status", 2),
            new("G2", "Marriage Certificate", "Civil Status", 3),
            new("G3", "Family Book Copy", "Civil Status", 5),
            new("G4", "Good Conduct Certificate", "Legal", 4),
            new("G5", "Driving License Renewal", "Transport", 20),
            new("G6", "Vehicle Registration", "Transport", 35),
            new("G7", "Business License Extract", "Commercial", 12),
            new("G8", "Tax Clearance Certificate", "Commercial", 8)
        });

        JsonStorage.Initialize("applications.json", new List<Application>());
        JsonStorage.Initialize("requests.json", new List<ServiceRequest>());
        JsonStorage.Initialize("payments.json", new List<Payment>());
    }

    public bool Login(bool administratorLogin)
    {
        var name = _ui.ReadString("Username: ");
        var password = _ui.ReadString("Password: ");

        if (administratorLogin &&
            name.Equals("ad", StringComparison.OrdinalIgnoreCase) &&
            password == "0")
        {
            _currentAdministrator = new Administrator("ad", "0");
            _currentCitizen = null;
            _ui.ShowMessage("Administrator login successful.");
            return true;
        }

        if (!administratorLogin)
        {
            var citizen = Citizen.GetByName(name);
            if (citizen != null && citizen.VerifyCredentials(name, password))
            {
                _currentCitizen = citizen;
                _currentAdministrator = null;
                _ui.ShowMessage("Citizen login successful.");
                return true;
            }
        }

        _ui.ShowMessage("Invalid credentials.");
        return false;
    }

    public void Logout()
    {
        _currentCitizen = null;
        _currentAdministrator = null;
        _ui.ShowMessage("Logged out.");
    }

    public void RunUserMenu()
    {
        while (_currentCitizen != null || _currentAdministrator != null)
        {
            var user = (User?)_currentCitizen ?? _currentAdministrator;
            if (user == null)
            {
                return;
            }

            Console.WriteLine();
            _ui.DisplayMenu(user);
            var choice = _ui.ReadChoice("Select option: ");

            if (_currentCitizen != null)
            {
                if (HandleCitizenChoice(choice))
                {
                    return;
                }
            }
            else
            {
                if (HandleAdministratorChoice(choice))
                {
                    return;
                }
            }
        }
    }

    public bool HandleCitizenChoice(int choice)
    {
        switch (choice)
        {
            case 1:
                CreateApplication();
                break;
            case 2:
                UpdateApplication();
                break;
            case 3:
                ViewApplications();
                break;
            case 4:
                SubmitServiceRequest();
                break;
            case 5:
                PayForServiceRequest();
                break;
            case 6:
                Logout();
                return true;
            default:
                _ui.ShowMessage("Invalid option.");
                break;
        }
        return false;
    }

    public bool HandleAdministratorChoice(int choice)
    {
        switch (choice)
        {
            case 1:
                AddNewDocument();
                break;
            case 2:
                ViewAllServiceRequests();
                break;
            case 3:
                ViewAllDocuments();
                break;
            case 4:
                ViewAllPayments();
                break;
            case 5:
                ViewFinancialReport();
                break;
            case 6:
                Logout();
                return true;
            default:
                _ui.ShowMessage("Invalid option.");
                break;
        }
        return false;
    }

    public void CreateApplication()
    {
        if (_currentCitizen == null)
        {
            return;
        }

        _ui.DisplayDocuments(Document.GetAll());
        var ids = _ui.SelectDocuments();
        if (ids.Count == 0)
        {
            _ui.ShowMessage("At least one document must be selected.");
            return;
        }

        var applicationId = _ui.ReadString("Enter application ID: ");
        if (Application.GetById(applicationId) != null)
        {
            _ui.ShowMessage("Application ID already exists.");
            return;
        }

        var application = new Application(applicationId, _currentCitizen.Name);
        foreach (var id in ids)
        {
            application.AddDocument(id);
        }
        application.Save();
        _ui.ShowMessage($"Application {applicationId} created. Subtotal: {application.Subtotal:0.00} JOD");
    }

    public void UpdateApplication()
    {
        if (_currentCitizen == null)
        {
            return;
        }

        var applications = Application.GetByCitizen(_currentCitizen.Name);
        _ui.DisplayApplications(applications);
        if (applications.Count == 0)
        {
            return;
        }

        var applicationId = _ui.ReadString("Enter application ID: ");
        var application = applications.FirstOrDefault(item =>
            string.Equals(item.Id, applicationId, StringComparison.OrdinalIgnoreCase));
        if (application == null)
        {
            _ui.ShowMessage("Application not found.");
            return;
        }

        Console.WriteLine("1. Add Document");
        Console.WriteLine("2. Remove Document");
        var action = _ui.ReadChoice("Select action: ");
        if (action == 1)
        {
            _ui.DisplayDocuments(Document.GetAll());
            foreach (var id in _ui.SelectDocuments())
            {
                application.AddDocument(id);
            }
        }
        else if (action == 2)
        {
            _ui.DisplayDocuments(application.GetDocuments());
            var id = _ui.ReadString("Enter document ID to remove: ");
            application.RemoveDocument(id);
        }
        else
        {
            _ui.ShowMessage("Invalid action.");
            return;
        }

        application.Save();
        _ui.ShowMessage($"Application updated. Subtotal: {application.Subtotal:0.00} JOD");
    }

    public void ViewApplications()
    {
        if (_currentCitizen != null)
        {
            _ui.DisplayApplications(Application.GetByCitizen(_currentCitizen.Name));
        }
    }

    public void SubmitServiceRequest()
    {
        if (_currentCitizen == null)
        {
            return;
        }

        var applications = Application.GetByCitizen(_currentCitizen.Name);
        _ui.DisplayApplications(applications);
        if (applications.Count == 0)
        {
            return;
        }

        var applicationId = _ui.ReadString("Enter application ID: ");
        var application = applications.FirstOrDefault(item =>
            string.Equals(item.Id, applicationId, StringComparison.OrdinalIgnoreCase));
        if (application == null)
        {
            _ui.ShowMessage("Application not found.");
            return;
        }

        var requestNumber = _ui.ReadString("Enter request number: ");
        if (ServiceRequest.GetAll().Any(request =>
            string.Equals(request.RequestNumber, requestNumber, StringComparison.OrdinalIgnoreCase)))
        {
            _ui.ShowMessage("Request number already exists.");
            return;
        }

        var destination = _ui.SelectDestination();
        var request = new ServiceRequest(requestNumber, application, destination);
        request.Save();
        application.Delete();
        _ui.ShowMessage(
            $"Request {requestNumber} submitted. Discount: {request.DiscountAmount:0.00} JOD, " +
            $"Delivery: {request.DeliveryFee:0.00} JOD, Total: {request.TotalAmount:0.00} JOD.");
    }

    public void PayForServiceRequest()
    {
        if (_currentCitizen == null)
        {
            return;
        }

        var requests = ServiceRequest.GetPendingByCitizen(_currentCitizen.Name);
        _ui.DisplayRequests(requests);
        if (requests.Count == 0)
        {
            return;
        }

        var requestNumber = _ui.ReadString("Enter request number: ");
        var request = requests.FirstOrDefault(item =>
            string.Equals(item.RequestNumber, requestNumber, StringComparison.OrdinalIgnoreCase));
        if (request == null)
        {
            _ui.ShowMessage("Pending request not found.");
            return;
        }

        if (!_currentCitizen.DeductBalance(request.TotalAmount))
        {
            _ui.ShowMessage("Insufficient wallet balance.");
            return;
        }

        request.MarkAsIssued();
        request.Save();
        var paymentId = _ui.ReadString("Enter payment ID: ");
        new Payment(paymentId, request.RequestNumber, request.TotalAmount).Add();
        _ui.ShowMessage(
            $"Payment successful. Remaining balance: {_currentCitizen.Balance:0.00} JOD.");
    }

    public void AddNewDocument()
    {
        var id = _ui.ReadString("Enter document ID: ");
        if (Document.GetById(id) != null)
        {
            _ui.ShowMessage("Document ID already exists.");
            return;
        }

        var name = _ui.ReadString("Enter document name: ");
        var category = _ui.SelectCategory();
        var fee = _ui.ReadDecimal("Enter document fee: ");
        new Document(id, name, category, fee).Add();
        _ui.ShowMessage("Document added.");
    }

    public void ViewAllServiceRequests()
        => _ui.DisplayRequests(ServiceRequest.GetAll());

    public void ViewAllDocuments()
        => _ui.DisplayDocuments(Document.GetAll());

    public void ViewAllPayments()
        => _ui.DisplayPayments(Payment.GetAll());

    public void ViewFinancialReport()
    {
        var requests = ServiceRequest.GetAll();
        var payments = Payment.GetAll();
        var discounts = requests.Sum(request => request.DiscountAmount);
        var deliveryFees = requests.Sum(request => request.DeliveryFee);
        var paymentTotal = payments.Sum(payment => payment.Amount);

        Console.WriteLine($"Total digital-service discounts: {discounts:0.00} JOD");
        Console.WriteLine($"Total delivery fees: {deliveryFees:0.00} JOD");
        Console.WriteLine($"Total payments: {paymentTotal:0.00} JOD");
    }
}
