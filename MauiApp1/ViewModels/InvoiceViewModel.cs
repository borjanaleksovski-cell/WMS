using MauiApp1.Helpers;
using MauiApp1.Models;
using MauiApp1.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WMSData.Entities;
using WMSLogic.Interfaces;

namespace MauiApp1.ViewModels;

public class InvoiceViewModel : BaseViewModel
{
    private readonly InvoiceService _invoiceService;

    public ObservableCollection<InvoiceModel> Invoices { get; } = new();

    public InvoiceViewModel(InvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
        LoadInvoicesAsync();
    }

    public async void LoadInvoicesAsync()
    {
        Invoices.Clear();
        var list = await _invoiceService.GetInvoicesAsync();
        foreach (var inv in list)
            Invoices.Add(inv);
    }
}

