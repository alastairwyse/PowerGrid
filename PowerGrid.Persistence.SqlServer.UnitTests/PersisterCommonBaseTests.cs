/*
 * Copyright 2026 Alastair Wyse (https://github.com/alastairwyse/PowerGrid/)
 * 
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 * 
 *     http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;
using NUnit.Framework;

namespace PowerGrid.Persistence.SqlServer.UnitTests
{
    /// <summary>
    /// Unit tests for the PowerGrid.Persistence.SqlServer.PersisterCommonBase class.
    /// </summary>
    /// <remarks>As <see cref="PersisterCommonBase{TEntity, TCommonKeyProperties, TOuterKeyProperties, TGridItem, TGridItemPTO}"/></remarks> is abstract, tests are performed via <see cref="StockPricePersister"/>.
    public class PersisterCommonBaseTests : PersisterTestsBase
    {
        private StockPricePersister testStockPricePersister;

        [Test]
        public void Constructor_ConnectionStringParameterNull()
        {
            var e = Assert.Throws<ArgumentException>(delegate
            {
                testStockPricePersister = new StockPricePersister(null, 5, 10, 0, mockLogger);
            });

            Assert.That(e.Message, Does.StartWith($"Parameter 'connectionString' must contain a value."));
            Assert.That(e.ParamName == "connectionString");
        }

        [Test]
        public void Constructor_ConnectionStringParameterWhitespace()
        {
            var e = Assert.Throws<ArgumentException>(delegate
            {
                testStockPricePersister = new StockPricePersister(" ", 5, 10, 0, mockLogger);
            });

            Assert.That(e.Message, Does.StartWith($"Parameter 'connectionString' must contain a value."));
            Assert.That(e.ParamName == "connectionString");
        }

        [Test]
        public void Constructor_OperationTimeoutParameterLessThanZero()
        {
            var e = Assert.Throws<ArgumentOutOfRangeException>(delegate
            {
                testStockPricePersister = new StockPricePersister(testConnectionString, 5, 10, -1, mockLogger);
            });

            Assert.That(e.Message, Does.StartWith($"Parameter 'operationTimeout' with value -1 cannot be less than 0."));
            Assert.That(e.ParamName == "operationTimeout");
        }

        [Test]
        public void Constructor_RetryCountParameterLessThanZero()
        {
            var e = Assert.Throws<ArgumentOutOfRangeException>(delegate
            {
                testStockPricePersister = new StockPricePersister(testConnectionString, -1, 10, 0, mockLogger);
            });

            Assert.That(e.Message, Does.StartWith($"Parameter 'retryCount' with value -1 cannot be less than 0."));
            Assert.That(e.ParamName == "retryCount");
        }

        [Test]
        public void Constructor_RetryCountParameterGreaterThan59()
        {
            var e = Assert.Throws<ArgumentOutOfRangeException>(delegate
            {
                testStockPricePersister = new StockPricePersister(testConnectionString, 60, 10, 0, mockLogger);
            });

            Assert.That(e.Message, Does.StartWith($"Parameter 'retryCount' with value 60 cannot be greater than 59."));
            Assert.That(e.ParamName == "retryCount");
        }

        [Test]
        public void Constructor_RetryIntervalParameterLessThanZero()
        {
            var e = Assert.Throws<ArgumentOutOfRangeException>(delegate
            {
                testStockPricePersister = new StockPricePersister(testConnectionString, 5, -1, 0, mockLogger);
            });

            Assert.That(e.Message, Does.StartWith($"Parameter 'retryInterval' with value -1 cannot be less than 0."));
            Assert.That(e.ParamName == "retryInterval");
        }

        [Test]
        public void Constructor_RetryIntervalParameterGreaterThan120()
        {
            var e = Assert.Throws<ArgumentOutOfRangeException>(delegate
            {
                testStockPricePersister = new StockPricePersister(testConnectionString, 5, 121, 0, mockLogger);
            });

            Assert.That(e.Message, Does.StartWith($"Parameter 'retryInterval' with value 121 cannot be greater than 120."));
            Assert.That(e.ParamName == "retryInterval");
        }
    }
}
