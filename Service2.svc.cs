using HashPass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace GroupProject
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service2" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service2.svc or Service2.svc.cs at the Solution Explorer and start debugging.
    public class Service2 : IService2
    {

        DataClasses1DataContext db = new DataClasses1DataContext();

        public int Register(string name, string surname, string phone_number, string email, string password, string confirm, char type)
        {
            var hashedPassword = Secrecy.HashPassword(password);
            var tempUser = (from u in db.Users
                            where u.User_Email.Equals(email) &&
                            u.User_Password_Hash.Equals(hashedPassword)
                            select u).FirstOrDefault();
            if (tempUser == null)
            {
                // we can proceed with registering
                var objUser = new User();
                objUser.User_Name = name;
                objUser.User_Surname = surname;
                objUser.User_Phone_Number = phone_number;
                objUser.User_Email = email;
                objUser.User_Password_Hash = hashedPassword;
                objUser.User_Type = type;
                objUser.User_Acc_Creation_Date = DateTime.Now.Date;
                objUser.User_Activity = true;
                // add user to user table
                db.Users.InsertOnSubmit(objUser);
                try
                {
                    //Successful Registration
                    db.SubmitChanges();
                    return 0;
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    return -1;
                }
            }
            else
            {
                // the user already exists
                return 1;
            }
        }

        public User login(string email, string password)
        {
            var hashedPassword = Secrecy.HashPassword(password);
            var user = (from u in db.Users
                        where u.User_Email.Equals(email) &&
                        u.User_Password_Hash.Equals(hashedPassword)
                        select u).FirstOrDefault();
            if (user == null)
            {
                // the user does not exist
                return null;
            }
            else
            {
                User newUser = new User
                {
                    User_Acc_Creation_Date = user.User_Acc_Creation_Date,
                    User_Activity = user.User_Activity,
                    User_Email = user.User_Email,
                    User_ID = user.User_ID,
                    User_isOnline = user.User_isOnline,
                    User_Name = user.User_Name,
                    User_Password_Hash = user.User_Password_Hash,
                    User_Phone_Number = user.User_Phone_Number,
                    User_Surname = user.User_Surname,
                    User_Type = user.User_Type,
                    User_Address = user.User_Address,
                    User_Card_Name = user.User_Card_Name,
                    User_Card_No = user.User_Card_No,
                    User_Security_Code = user.User_Security_Code,
                    User_Valid_Thru = user.User_Valid_Thru
                    
                    
                };
                return newUser;
            }
        }

        public Product getProduct(int prod_ID)
        {

            var np = (from p in db.Products
                           where p.Product_ID.Equals(prod_ID)
                           select p).FirstOrDefault();

            Product newProduct = new Product();
            newProduct = new Product
            {
                Product_ID = np.Product_ID,
                Product_Availability = np.Product_Availability,
                Product_Image = np.Product_Image,
                Product_Name = np.Product_Name,
                Product_Price = np.Product_Price,
                Product_Quantity = np.Product_Quantity,
                Product_Description = np.Product_Description,
                Product_Updated_At = np.Product_Updated_At,
                Category_ID = np.Category_ID
            };

            if (newProduct != null)
            {
                return newProduct;
            }
            else
            {
                return null;
            }
        }

        public List<Product> getActiveProducts(int catID)
        {
            dynamic products = (from p in db.Products
                                where p.Product_Availability.Equals(true) && p.Category_ID.Equals(catID)
                                select p).DefaultIfEmpty();

            if (products != null)
            {
                List<Product> activeProducts = new List<Product>();
                Product product = null;

                foreach (Product np in products)
                {
                    product = new Product
                    {
                        Product_ID = np.Product_ID,
                        Product_Availability = np.Product_Availability,
                        Product_Image = np.Product_Image,
                        Product_Name = np.Product_Name,
                        Product_Price = np.Product_Price,
                        Product_Quantity = np.Product_Quantity,
                        Product_Updated_At = np.Product_Updated_At,
                        Category_ID = np.Category_ID
                    };

                    activeProducts.Add(product);
                }

                return activeProducts;
            }
            else
            {
                return null;
            }
        }



        public bool isProdAdded(int category_ID, string product_name, string product_image, decimal product_price, string product_description,int product_quantity, bool product_availability, DateTime product_UpdatedAt)
        {
            {
                Product newProduct = new Product
                {
                    Category_ID=category_ID,
                    Product_Name = product_name,
                    Product_Availability = product_availability,
                    Product_Description=product_description,
                    Product_Image=product_image,
                    Product_Price = product_price,
                    Product_Quantity = product_quantity,
                    Product_Updated_At = product_UpdatedAt
                };

                try
                {
                    db.Products.InsertOnSubmit(newProduct);
                    db.SubmitChanges();

                    return true;
                }
                catch (Exception x)
                {
                    x.GetBaseException();
                    return false;
                }
            }
        }

        public bool editProduct(Product product)
        {
            var prod = (from p in db.Products 
                        where p.Product_ID.Equals(product.Product_ID) 
                        select p).FirstOrDefault();

            if (prod != null)
            {
                prod.Product_Availability = product.Product_Availability;
                prod.Product_Description = product.Product_Description;
                prod.Product_Image = product.Product_Image;
                prod.Product_Name = product.Product_Name;
                prod.Product_Price = product.Product_Price;
                prod.Product_Quantity = product.Product_Quantity;
                prod.Product_Updated_At = DateTime.Now;

                if (product.Category_ID == null)
                {
                    prod.Category = null; // removes the category relationship
                }
                else
                {
                    var category = db.Categories.FirstOrDefault(c => c.Category_ID == product.Category_ID);
                    if (category != null)
                    {
                        prod.Category = category;
                    }
                }


                db.SubmitChanges();
                return true;
            }

            return false;
        }


        public Invoice getInvoice(int invoice_id)
        {
            var inv = (from i in db.Invoices
                       where i.Invoice_ID.Equals(invoice_id)
                       select i).FirstOrDefault();

            //
            if(inv != null)
            {
                Invoice newInv = new Invoice
                {
                   Invoice_ID = inv.Invoice_ID,
                   Customer_ID = inv.Customer_ID,
                   Invoice_Created_Date = inv.Invoice_Created_Date
                };
                return newInv;
            }
            else
            {
                return null;
            }
        }

        public List<Invoice> getInvoices(int Customer_ID)
        {
            dynamic invoices = (from i in db.Invoices
                                where i.Customer_ID.Equals(Customer_ID)
                                select i).DefaultIfEmpty();

            if(invoices != null)
            {
                List<Invoice> newInvoices = new List<Invoice>();
                Invoice inv;
                foreach (Invoice i in invoices)
                {
                    inv = new Invoice
                    {
                        Invoice_ID = i.Invoice_ID,
                        Customer_ID = i.Customer_ID,
                        Invoice_Created_Date = i.Invoice_Created_Date
                    };

                    newInvoices.Add(inv);
                }

                return newInvoices;
            }
            else
            {
                return null;
            }
        }

        public bool addInvoice(int customer_ID)
        {
            var inv = new Invoice
            {
                Invoice_Created_Date = DateTime.Now,
                Customer_ID = customer_ID
            };

            try
            {
                db.Invoices.InsertOnSubmit(inv);
                db.SubmitChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool addInvoiceLine(int invoice_id, int product_id, int invoiceline_quantity)
        {
            var invLine = new Invoiceline
            {
                Invoice_ID = invoice_id,
                Invoiceline_Quantity = invoiceline_quantity,
                Product_ID = product_id
            };

            try
            {
                db.Invoicelines.InsertOnSubmit(invLine);
                db.SubmitChanges();

                return true;
            }
            catch(Exception x)
            {
                x.GetBaseException();
                return false;
            }
        }

        public bool addCard(string card_acc, int Customer_ID, string card_number, string card_cvv, DateTime exp_date, int card_isActive)
        {
            var objCard = (from c in db.Cards
                           where c.Card_Acc_Number.Equals(card_acc) &&
                           c.Customer_ID.Equals(Customer_ID) &&
                           c.Card_Sec_Code.Equals(card_cvv)
                           select c).FirstOrDefault();

            if (objCard == null)
            {
                //adding card if it does not exist
                var TempCard = new Card
                {
                    Card_Acc_Number = card_acc,
                    Customer_ID = Customer_ID,
                    Card_Number = card_number,
                    Card_Sec_Code = card_cvv,
                    Card_Exp_date = exp_date,

                };

                //add card to database
                try
                {

                    db.Cards.InsertOnSubmit(TempCard);
                    //notify databse of changes
                    db.SubmitChanges();

                    return true;
                }
                catch (Exception x)
                {
                    x.GetBaseException();
                    return false;
                }

            }
            else 
            {
                //if card does exist
                return false;
            }
        }

        public List<Invoiceline> getIvoiceLineItems(int inv_id)
        {
            dynamic lineItems = (from i in db.Invoicelines
                                where i.Invoice_ID.Equals(inv_id)
                                select i).DefaultIfEmpty();

            

            if (lineItems != null)
            {
                List<Invoiceline> newLineItems = new List<Invoiceline>();
                Invoiceline inv;
                foreach (Invoiceline i in lineItems)
                {
                    inv = new Invoiceline
                    {
                       Invoiceline_ID = i.Invoiceline_ID,
                       Invoiceline_Quantity = i.Invoiceline_Quantity,
                       Invoice_ID = i.Invoice_ID,
                       Product_ID = i.Product_ID
                    };

                    newLineItems.Add(inv);
                }

               
                return newLineItems;
            }
            else
            {
                return null;
            }
        }

        public bool addOrder(int customer_id, String order_Delivery_Staus, int invoice_id)
        {
            var order = new Order
            {
                Customer_ID = customer_id,
                Order_Delivery_Status = "Pending",
                Order_Date = DateTime.Now,
                Invoice_ID = invoice_id
            };

            try
            {
                db.Orders.InsertOnSubmit(order);
                db.SubmitChanges();

                return true;
            }
            catch(Exception x)

            {
                x.GetBaseException();
                return false;
            }
        }

        public Order getOrder(int order_id)
        {
            var order = (from u in db.Orders 
                         where u.Order_ID.Equals(order_id) 
                         select u).FirstOrDefault();

            

            if(order != null)
            {
                Order newOrder = new Order
                {
                    Order_Date = order.Order_Date,
                    Order_Delivery_Status = order.Order_Delivery_Status,
                    Customer_ID = order.Customer_ID,
                    Invoice_ID = order.Invoice_ID
                };

                return newOrder;
            }
            else
            {
                return null;
            }
        }

        public List<Order> getOrders()
        {
            dynamic orders= (from o in db.Orders
                                 select o).DefaultIfEmpty();

            List<Order> newOrders = new List<Order>();
            Order order;

            if (orders != null)
            {
                foreach (Order o in orders)
                {
                    order = new Order
                    {
                       Order_ID = o.Order_ID,
                       Customer_ID = o.Customer_ID,
                       Order_Date = o.Order_Date,
                       Order_Delivery_Status = o.Order_Delivery_Status,
                       Invoice_ID = o.Invoice_ID
                    };
                    newOrders.Add(order);
                }

               
                return newOrders;
            }
            else
            {
                return null;
            }
        }

        public bool editOrderStatus(int orderID, string status)
        {
            var order = (from o in db.Orders
                        where o.Order_ID.Equals(orderID)
                        select o).FirstOrDefault();

            if(order != null)
            {
                order.Order_Delivery_Status = status;
                db.SubmitChanges();

                return true;
            }
            else
            {
                return false;
            }
        }

        public List<User> getUsers()
        {
            dynamic users = (from u in db.Users
                              select u).DefaultIfEmpty();

            

            if (users != null)
            {
                List<User> newUsers = new List<User>();
                User newUser;


                foreach (User user in users)
                {
                    newUser = new User
                    {
                        User_Acc_Creation_Date = user.User_Acc_Creation_Date,
                        User_Activity = user.User_Activity,
                        User_Email = user.User_Email,
                        User_ID = user.User_ID,
                        User_isOnline = user.User_isOnline,
                        User_Name = user.User_Name,
                        User_Password_Hash = user.User_Password_Hash,
                        User_Phone_Number = user.User_Phone_Number,
                        User_Surname = user.User_Surname,
                        User_Type = user.User_Type,
                    };
                    newUsers.Add(newUser);
                }


                return newUsers;
            }
            else
            {
                return null;
            }
        }

        public List<Product> getAllProducts()
        {
            dynamic products = (from p in db.Products
                                where p.Product_Availability.Equals(true)
                                select p).DefaultIfEmpty();

            if (products != null)
            {
                List<Product> activeProducts = new List<Product>();
                Product product = null;

                foreach (Product np in products)
                {
                    product = new Product
                    {
                        Product_ID = np.Product_ID,
                        Product_Availability = np.Product_Availability,
                        Product_Image = np.Product_Image,
                        Product_Name = np.Product_Name,
                        Product_Price = np.Product_Price,
                        Product_Quantity = np.Product_Quantity,
                        Product_Updated_At = np.Product_Updated_At,
                        Category_ID = np.Category_ID
                    };

                    activeProducts.Add(product);
                }

                return activeProducts;
            }
            else
            {
                return null;
            }
        }

        public bool deleteProduct(int prod_id)
        {
            var prod = (from p in db.Products
                        where p.Product_ID.Equals(prod_id)
                        select p).FirstOrDefault();

            if (prod != null)
            {
                try
                {
                    db.Products.DeleteOnSubmit(prod);
                    db.SubmitChanges();
                }
                catch(Exception x)
                {
                    x.GetBaseException();
                    return false;
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public Category getCategory(int catID)
        {
            var cat = (from c in db.Categories 
                       where c.Category_ID.Equals(catID) 
                       select c).FirstOrDefault();

            if(cat != null)
            {
                Category newCat = new Category
                {
                    Category_ID = cat.Category_ID,
                    Category_Name = cat.Category_Name
                };

                return newCat;
            }
            else
            {
                return null;
            }
        }

        public List<Product> getProductsByQuery(string query)
        {
            // Get all products that match, or an empty list if none match
            var products = (from p in db.Products
                            where p.Product_Name.Contains(query)
                            select p).ToList();

            // If no matches, just return an empty list
            if (products == null || products.Count == 0)
            {
                return new List<Product>();
            }

            // Create a copy list (if you really need to project manually)
            List<Product> activeProducts = new List<Product>();

            foreach (Product np in products)
            {
                Product product = new Product
                {
                    Product_ID = np.Product_ID,
                    Product_Availability = np.Product_Availability,
                    Product_Image = np.Product_Image,
                    Product_Name = np.Product_Name,
                    Product_Price = np.Product_Price,
                    Product_Quantity = np.Product_Quantity,
                    Product_Updated_At = np.Product_Updated_At,
                    Category_ID = np.Category_ID
                };

                activeProducts.Add(product);
            }

            return activeProducts;
        }


        public List<Invoice> getAllInvoices()
        {
            dynamic invoices = (from i in db.Invoices
                                select i).DefaultIfEmpty();

            if (invoices != null)
            {
                List<Invoice> newInvoices = new List<Invoice>();
                Invoice inv;
                foreach (Invoice i in invoices)
                {
                    inv = new Invoice
                    {
                        Invoice_ID = i.Invoice_ID,
                        Customer_ID = i.Customer_ID,
                        Invoice_Created_Date = i.Invoice_Created_Date
                    };

                    newInvoices.Add(inv);
                }

                return newInvoices;
            }
            else
            {
                return null;
            }
        }

        public bool editUser(int id,string address,string cardholdername,string cardno,string cvv,string expdate)
        {
            var Duser = (from u in db.Users
                         where u.User_ID.Equals(id)
                         select u).FirstOrDefault();

            if (Duser != null)
            {
                try
                {
                    Duser.User_Address = address;
                    Duser.User_Card_No = cardno;
                    Duser.User_Valid_Thru = expdate;
                    Duser.User_Card_Name =cardholdername;
                    Duser.User_Security_Code =cvv;

                   

                    db.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error updating user: " + ex.Message);
                    return false;
                }
            }

            return false;
        }


        public User getUser(int user_id)
        {
            var user = (from u in db.Users
                      where u.User_ID.Equals(user_id)
                      select u).FirstOrDefault();

            User newUser = new User();
            newUser = new User
            {
                User_Address = user.User_Address,
                User_Card_No = user.User_Card_No,
                User_Valid_Thru = user.User_Valid_Thru,
                User_Card_Name = user.User_Card_Name,
                User_Security_Code = user.User_Security_Code
            };

            if (newUser != null)
            {
                return newUser;
            }
            else
            {
                return null;
            }
        }

        public List<Invoiceline> getInvoiceLineItems(int invoiceID)
        {
            var invLines = (from i in db.Invoicelines
                       where i.Invoice_ID.Equals(invoiceID)
                       select i).DefaultIfEmpty();

            if (invLines != null)
            {
                List<Invoiceline> newInvoiceLines = new List<Invoiceline>();
                Invoiceline invLine;
                foreach (Invoiceline i in invLines)
                {
                    invLine = new Invoiceline
                    {
                        Invoiceline_Quantity = i.Invoiceline_Quantity,
                        Product_ID = i.Product_ID,
                        Invoice_ID = i.Invoice_ID,
                        Invoiceline_ID = i.Invoiceline_ID
                   
                    };

                    newInvoiceLines.Add(invLine);
                }

                return newInvoiceLines;
            }
            else
            {
                return null;
            }
        }

        public List<Invoiceline> getAllInvoiceLineItems()
        {
            var invLines = (from i in db.Invoicelines
                            
                            select i).DefaultIfEmpty();

            if (invLines != null)
            {
                List<Invoiceline> newInvoiceLines = new List<Invoiceline>();
                Invoiceline invLine;
                foreach (Invoiceline i in invLines)
                {
                    invLine = new Invoiceline
                    {
                        Invoiceline_Quantity = i.Invoiceline_Quantity,
                        Product_ID = i.Product_ID,
                        Invoice_ID = i.Invoice_ID,
                        Invoiceline_ID = i.Invoiceline_ID

                    };

                    newInvoiceLines.Add(invLine);
                }

                return newInvoiceLines;
            }
            else
            {
                return null;
            }
        }

    }
}
