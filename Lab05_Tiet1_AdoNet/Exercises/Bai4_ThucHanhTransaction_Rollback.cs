using System;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai4_ThucHanhTransaction_Rollback
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== TIẾT 4: THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION ===");
            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    connection.Open();
                    SqlTransaction transaction = connection.BeginTransaction();
                    try
                    {
                        Console.WriteLine("-> Bắt đầu phiên giao dịch...");
                        string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                        using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                        {
                            cmd1.Parameters.AddWithValue("@Qty", 5);
                            cmd1.Parameters.AddWithValue("@Id", 1);
                            int r1 = cmd1.ExecuteNonQuery();
                            Console.WriteLine($"-> Bước 1: Đã trừ tồn kho SP 1 (Số dòng tác động: {r1}).");
                        }

                        Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");
                        bool isInventoryShortage = true; // Giả lập mặt hàng thứ 2 hết kho
                        if (isInventoryShortage)
                        {
                            throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                        }

                        transaction.Commit();
                        Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                        try
                        {
                            transaction.Rollback();
                            Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                            Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP 1 không bị trừ!");
                        }
                        catch (Exception rollbackEx)
                        {
                            Console.WriteLine($"-> [LỖI ROLLBACK]: {rollbackEx.Message}");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI KẾT NỐI SQL]: {ex.Message}");
                }
            }
        }
    }
}
