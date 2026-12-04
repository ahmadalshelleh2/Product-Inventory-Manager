using System.Text.Json;


namespace ProductInventoryManager

{
    internal class Program
    {
        static void ShowMenu()
        {
            Console.WriteLine("Welcome to Product Inventory Manager!");
            Console.WriteLine("1. Add Product\r\n2. View Products\r\n3. Search for a Product\r\n4. Update a Product\r\n5. Delete a Product\r\n6. Exit");
        }
        static void SaveProducts (List<Product> products, string filePath)
        {
            string saveproducts = JsonSerializer.Serialize(products);
            File.WriteAllText(filePath, saveproducts);
        }
        static void AddProduct(List<Product> products, string filePath)
        {
            Console.WriteLine("Add Product selected");
            var newProduct = new Product();
            //////////////////////////////ID OF PRODUCT/////////////////////////////
            bool success = false;
            do
            {
                Console.WriteLine("Enter ID of Product");
                if (int.TryParse(Console.ReadLine(), out int id) && id > 0)
                {
                    bool idExists = false;
                    foreach (var i in products)
                    {
                        if (i.Id == id)
                        {
                            Console.WriteLine(" The Id is exixt");
                            idExists = true;
                        }
                    }
                    if (idExists == false)
                    {
                        newProduct.Id = id;
                        success = true;
                    }
                }

                else
                    Console.WriteLine("Invalid ID!");
            } while (success == false);
            ////////////////////////////////NAME OF PRODUCT//////////////////////////////////////
            string? nameInput = "";
            do
            {
                Console.WriteLine(" Enter the Name of product");
                nameInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nameInput))
                    Console.WriteLine("Invalid Name ");
                else
                    newProduct.Name = nameInput;
            } while (string.IsNullOrWhiteSpace(nameInput));
            ////////////////////////////PRICE OF PRODUCT//////////////////////////////////
            bool successPrice = false;
            do
            {
                Console.WriteLine("Enter a Price of Product");
                if (decimal.TryParse(Console.ReadLine(), out decimal price) && price > 0)
                {
                    newProduct.Price = price;
                    successPrice = true;
                }
                else
                    Console.WriteLine("Invalid Price");
            } while (successPrice == false);
            ////////////////////////////QUANTITY////////////////////////////////////////
            bool successQuantity = false;
            do
            {
                Console.WriteLine("Enter the Quantity of Product");
                if (int.TryParse(Console.ReadLine(), out int quantity) && quantity >= 0)
                {
                    newProduct.Quantity = quantity;
                    successQuantity = true;
                }
                else
                    Console.WriteLine("Invalid Quantity!!");
            } while (successQuantity == false);
            products.Add(newProduct);
            SaveProducts(products, filePath);
            //Console.WriteLine(json);
            Console.WriteLine("Product added successfully.");
        }
        static void ViewProducts(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine(" No products available.");
            }
            else
            {
                foreach (var i in products)
                {
                    Console.WriteLine($"Id of Product is: {i.Id} Name of Product is: {i.Name} Price of Product is: {i.Price} Quantity of product is {i.Quantity}");
                }
            }
        }
        static void SearchProduct(List<Product> products)
        {
            bool successSearchId = false;
            int searchId = 0;

            do
            {
                Console.WriteLine("Enter the id of product you need: ");
                if (int.TryParse(Console.ReadLine(), out int SearchId) && SearchId > 0)
                {
                    searchId = SearchId;
                    successSearchId = true;
                    bool productFound = false;
                    foreach (var item in products)
                    {
                        if (item.Id == searchId)
                        {
                            Console.WriteLine("product exist");
                            Console.WriteLine($"Id of Product is: {item.Id} Name of Product is: {item.Name} Price of Product is: {item.Price} Quantity of product is {item.Quantity}");
                            productFound = true;
                        }
                    }
                    if (productFound == false)
                        Console.WriteLine("Product does not exist.");
                }
                else
                    Console.WriteLine("Invalid input!!");
            } while (successSearchId == false);
        }
        static void UpdateProduct(List<Product> products, string filePath)
        {
            int updateId = 0;
            bool correctId = false;
            Product? productToUpdate = null;
            do
            {
                Console.WriteLine("Enter the id of product you need update: ");
                if (int.TryParse(Console.ReadLine(), out int Updateid) && Updateid > 0)
                {
                    updateId = Updateid;
                    correctId = true;
                    foreach (var x in products)
                    {
                        if (x.Id == updateId)
                        {
                            productToUpdate = x;
                        }
                    }
                }
                else
                    Console.WriteLine("Invalid input!!!");
            } while (correctId == false);
            if (productToUpdate == null)
                Console.WriteLine("Product not found!!!");
            else
            {
                bool correctname = false;
                do
                {
                    Console.WriteLine("Enter new name: ");
                    string? newName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(newName) == false)
                    {
                        productToUpdate.Name = newName;
                        correctname = true;
                    }
                    else
                        Console.WriteLine("Incorrect name!!!");
                } while (correctname == false);

                bool correctprice = false;
                do
                {
                    Console.WriteLine("Enter new price: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal nP) && nP > 0)
                    {
                        productToUpdate.Price = nP;
                        correctprice = true;
                    }
                    else
                        Console.WriteLine("Incorrect price!!!");

                } while (correctprice == false);

                bool correctquantity = false;

                do
                {
                    Console.WriteLine("Enter new Qauantity: ");
                    if (int.TryParse(Console.ReadLine(), out int nQ) && nQ >= 0)
                    {
                        productToUpdate.Quantity = nQ;
                        correctquantity = true;
                    }
                    else
                        Console.WriteLine("Incorrect Quantity!!!");
                } while (correctquantity == false);
                SaveProducts(products, filePath);
            }
        }
        static void DeleteProduct(List<Product> products, string filePath)
        {
            bool correctdelet = false;
            int deleteId = 0;
            do
            {
                Console.WriteLine("Enter the id of product you need to delet: ");
                if (int.TryParse(Console.ReadLine(), out int ID) && ID > 0)
                {
                    deleteId = ID;
                    correctdelet = true;
                }
                else
                    Console.WriteLine("Incorrect id !!!");

            } while (correctdelet == false);
            Product? productToDelete = null;
            foreach (var z in products)
            {
                if (z.Id == deleteId)
                {
                    productToDelete = z;
                }


            }
            if (productToDelete == null)
                Console.WriteLine("Product does not exist!!!");
            else
            {
                Console.WriteLine("Are you sure? Yes / No ");
                string? confirmation = Console.ReadLine();
                if (string.Equals(confirmation, "Yes", StringComparison.OrdinalIgnoreCase))
                {
                    products.Remove(productToDelete);
                    SaveProducts(products, filePath);
                    Console.WriteLine("Product deleted successfully.");
                }
                else
                    Console.WriteLine("delete canceled :)");

            }
        }
        static List<Product> LoadProducts(string  filePath)
        {
            if (File.Exists(filePath))
            {
                string fileContent = File.ReadAllText(filePath);
                List<Product> products = JsonSerializer.Deserialize<List<Product>>(fileContent) ?? new List<Product>();
                return products;
                //Console.WriteLine(fileContent);
            }
            else
                return new List<Product>();
        }
        static void Main(string[] args)
        {
            string input = "";
            string filePath = Path.Combine(AppContext.BaseDirectory, "products.json");
            List<Product> products = LoadProducts(filePath);

            do
            {
                ShowMenu();
                Console.Write("Choose an option: ");
                input = Console.ReadLine();

                if (input == "1")
                {
                    AddProduct(products, filePath);
                }
                else if (input == "2")
                {
                    ViewProducts(products);
                }
                else if (input == "3")
                {
                    SearchProduct(products);
                }
                else if (input == "4")
                {
                    UpdateProduct(products, filePath);
                }
                else if (input == "5")
                {
                    DeleteProduct(products, filePath);
                }
                else if (input == "6")
                    Console.WriteLine("Exit selected");
                else
                    Console.WriteLine("INVALID OPTION!!!");
            } while (input != "6");
        } 
        
    }
}
