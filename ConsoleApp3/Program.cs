int[] ints = { 10, 4,  6, 7, 8 }; // mảng ban đầu
Console.WriteLine("nhập số cần chèn"); // nhập số cần chèn
int X = int.Parse(Console.ReadLine());
Console.WriteLine("nhập vị trí cần chèn"); // nhập vị trí cần chèn
int k = int.Parse(Console.ReadLine());
if  (k < 0)
{
    Console.WriteLine("vị trí chèn không hợp lệ");
    return;
    }
int[] arr = new int[ints.Length + 1]; // tạo mảng mới có kích thước lớn hơn mảng ban đầu 1
Array.Copy(ints, arr, k); // sao chép các phần tử từ mảng ban đầu đến vị trí k
arr[k] = X; // chèn số X vào vị trí k
Array.Copy(ints, k, arr, k + 1, ints.Length - k); // sao chép các phần tử còn lại từ mảng ban đầu đến mảng mới
Console.WriteLine("mảng sau khi chèn: " + string.Join(", ", arr)); // in mảng
