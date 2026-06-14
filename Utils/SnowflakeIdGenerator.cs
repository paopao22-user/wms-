using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    /// <summary>
    /// 雪花算法全局唯一ID生成器
    /// 单例模式保证全局唯一生成器
    /// </summary>
    public class SnowflakeIdGenerator
    {
        // 单例全局唯一
        private static readonly SnowflakeIdGenerator _instance = new SnowflakeIdGenerator(1, 1);
        public static SnowflakeIdGenerator Instance => _instance;

        // 起始时间戳：2021-01-01（固定）
        private const long StartTime = 1609459200000L;

        // 各部分位数定义
        private const int WorkerIdBits = 5;
        private const int DataCenterIdBits = 5;
        private const int SequenceBits = 12;

        // 最大值计算
        private const long MaxWorkerId = -1L ^ (-1L << WorkerIdBits);
        private const long MaxDataCenterId = -1L ^ (-1L << DataCenterIdBits);
        private const long MaxSequence = -1L ^ (-1L << SequenceBits);

        // 移位偏移量
        private const int WorkerShift = SequenceBits;
        private const int DataCenterShift = SequenceBits + WorkerIdBits;
        private const int TimeShift = SequenceBits + WorkerIdBits + DataCenterIdBits;

        private readonly long _workerId;
        private readonly long _dataCenterId;
        private long _sequence;
        private long _lastTimeStamp = -1;

        private readonly object _lock = new object();

        private SnowflakeIdGenerator(long workerId, long dataCenterId)
        {
            if (workerId > MaxWorkerId || workerId < 0)
                throw new Exception("机器ID超出范围");
            if (dataCenterId > MaxDataCenterId || dataCenterId < 0)
                throw new Exception("机房ID超出范围");

            _workerId = workerId;
            _dataCenterId = dataCenterId;
        }

        /// <summary>
        /// 获取下一个唯一ID
        /// </summary>
        public long NextId()
        {
            lock (_lock)
            {
                long nowTime = GetNowTime();

                // 处理时间回拨
                if (nowTime < _lastTimeStamp)
                    throw new Exception("系统时间回拨，无法生成ID");

                // 同一毫秒内递增序号
                if (nowTime == _lastTimeStamp)
                {
                    _sequence = (_sequence + 1) & MaxSequence;
                    // 当前毫秒序号用尽，等待下一毫秒
                    if (_sequence == 0)
                        nowTime = GetNextTime(_lastTimeStamp);
                }
                else
                {
                    _sequence = 0;
                }

                _lastTimeStamp = nowTime;

                // 拼接唯一ID
                return ((nowTime - StartTime) << TimeShift)
                       | (_dataCenterId << DataCenterShift)
                       | (_workerId << WorkerShift)
                       | _sequence;
            }
        }

        private long GetNowTime()
        {
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
        }

        private long GetNextTime(long lastTime)
        {
            long now = GetNowTime();
            while (now <= lastTime)
                now = GetNowTime();
            return now;
        }
    }


}
