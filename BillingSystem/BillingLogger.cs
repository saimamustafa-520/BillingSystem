using System;

public class BillingLogger
{
    private Action<string> logWriter;

    public BillingLogger(Action<string> logAction)
    {
        logWriter = logAction;
    }

    public void OnItemAddedHandler(string name, int qty, double price, double total)
    {
        logWriter($"[{DateTime.Now:HH:mm:ss}] Item Added: {name} x{qty} = {total}");
    }

    public void OnBillCalculatedHandler(double subtotal, double discount, double finalTotal)
    {
        logWriter($"[{DateTime.Now:HH:mm:ss}] Bill Calculated: Subtotal={subtotal}, Discount={discount}, Total={finalTotal}");
    }

    public void OnBillClearedHandler()
    {
        logWriter($"[{DateTime.Now:HH:mm:ss}] Bill Cleared");
    }
}