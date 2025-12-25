

int[] price=  { 12, 15, 17 };
int i = 0;
do
{
    price[i] *= 4;
    Console.WriteLine(price[i]);
    i++;
} while (i < price.Length);

//foreach (int element in price)

//{
//    Console.WriteLine(element * 4);
//}





//do
//{
//    price[i] /= 20;
//    Console.WriteLine(price[i]);
//    i++;
//}
//while (i < price.Length);

//foreach (int element in price)
//{
//    Console.WriteLine(element / 20);
//}




//do
//{
//    price[i] /= 2;
//    Console.WriteLine(price[i]);
//    i++;
//} while (i < price.Length);

//foreach (int element in price) 
//{
//    Console.WriteLine(element / 2);
//}