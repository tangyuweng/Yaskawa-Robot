using System;
using YRCC.Packet;

namespace YRCC
{
    partial class YHSES
    {

        /// <summary>
        /// [RCC28] 讀取整數型(short)資料 (0x303)
        /// </summary>
        /// <param name="number"></param>
        /// <param name="count"></param>
        /// <param name="data"></param>
        /// <param name="err_code"></param>
        /// <returns></returns>
        public int ReadMultipleIntData(ushort number, ushort count, ref short[] data, out ushort err_code)
        {
            try
            {
                byte [] countBytes = BitConverter.GetBytes((int)count);
                var req = new PacketReq(PacketHeader.HEADER_DIVISION_ROBOT_CONTROL, 0,
                    0x303, number, 0, 0x33,
                    countBytes, 4);
                var ans = Transmit(req.ToBytes(), PORT_ROBOT_CONTROL);
                err_code = ans.added_status;
                if (ans.status == ERROR_SUCCESS)
                {
                    if (ans.data.Length > 4)
                    {
                        int dataCount = BitConverter.ToInt32(ans.data, 0);

                        // 計算短整數數量 (每個短整數佔用 2 個位元組)
                        int shortCount = (ans.data.Length - 4) / 2;
                        data = new short [shortCount];

                        // 正確地將位元組轉換為短整數
                        for (int i = 0; i < shortCount; i++)
                        {
                            data [i] = BitConverter.ToInt16(ans.data, 4 + i * 2);
                        }
                    }
                    else
                    {
                        // 如果只有數量沒有數據，返回空數組
                        data = new short [0];
                    }
                }
                return ans.status;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// [RCC28] 寫入整數型(short)資料 (0x303)
        /// </summary>
        /// <param name="number"></param>
        /// <param name="data"></param>
        /// <param name="err_code"></param>
        /// <returns></returns>
        public int WriteMultipleIntData(ushort number, short[] data, out ushort err_code)
        {
            try
            {
                byte [] countBytes = BitConverter.GetBytes(data.Length);
                byte [] dataBytes = new byte [data.Length * 2]; // 每個 short 佔用 2 個位元組
                for (int i = 0; i < data.Length; i++)
                {
                    byte [] shortBytes = BitConverter.GetBytes(data [i]);
                    dataBytes [i * 2] = shortBytes [0];
                    dataBytes [i * 2 + 1] = shortBytes [1];
                }

                byte [] requestData = new byte [countBytes.Length + dataBytes.Length];
                Array.Copy(countBytes, 0, requestData, 0, countBytes.Length);
                Array.Copy(dataBytes, 0, requestData, countBytes.Length, dataBytes.Length);

                var req = new PacketReq(PacketHeader.HEADER_DIVISION_ROBOT_CONTROL, 0,
                    0x303, number, 0, 0x34,
                    requestData, (ushort)requestData.Length);
                var ans = Transmit(req.ToBytes(), PORT_ROBOT_CONTROL);
                err_code = ans.added_status;
                return ans.status;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
