using System;

class Program
{
   public static void Main(string[] args)
    {
        ecommercials pur = new ecommercials();
        pur.buy();
    }
}
public class Ecommerce
{
    
    public void Product()
        {
            Console.WriteLine("select a product");
        }

}


public class SelecetedProduct
{
    public void Select()
    {
        Console.WriteLine("you have selected this product now you can buy it");
    }
}
public class Purchase
{
    public void Buying()
    {
        Console.WriteLine("you can buy the product");
    }
}

public class cart
{
    public void AddToCart()
    {
        Console.WriteLine("your gpurchasre has been added to cart");
    }
}

public class Shipping
{
    public void ShippingDetails()
    {
        Console.WriteLine("enter your shipping details");
    }
}

public class Adress
{
    public void ShippingAddress()
    {
        Console.WriteLine("enter your shipping address");
    }
}
public class Payment
{
    public void PaymentDetails()
    {
        Console.WriteLine("enter your payment details");
    }
}
public class Checkout
{
    public void Checkouted()
    {
        Console.WriteLine("you can checkout your purchase");
    }
}

public class Confirmation
{
    public void ConfirmationDetails()
    {
        Console.WriteLine("your purchase has been confirmed");
    }
}

