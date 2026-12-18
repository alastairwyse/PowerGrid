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
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using Microsoft.Data.SqlClient;
using PowerGrid.Core.UnitTests;
using PowerGrid.Grids;
using PowerGrid.Persistence.Metrics;
using ApplicationMetrics;
using NUnit.Framework;
using NSubstitute;

namespace PowerGrid.Persistence.SqlServer.UnitTests
{
    /// <summary>
    /// Unit tests for the PowerGrid.Persistence.SqlServer.BulkAddStoredProcedureEmitterBase class.
    /// </summary>
    /// <remarks>As <see cref="BulkAddStoredProcedureEmitterBase{TGridItem}"/> is abstract, tests are performed via an inner derived class.</remarks>
    public class BulkAddStoredProcedureEmitterBaseTests
    {
        protected TestUtilities testUtilities;
        protected ISqlConnectionShim mockSqlConnectionShim;
        protected ISqlTransactionShim mockSqlTransactionShim;
        protected ISqlCommandShim mockSqlCommandShim;
        protected SqlRetryLogicOption testSqlRetryLogicOption;
        protected List<SqlRetryingEventArgs> connectionRetryActionInvocationParameters;
        protected EventHandler<SqlRetryingEventArgs> connectionRetryAction;
        protected IMetricLogger mockMetricLogger;
        protected DateTime testTransactionTimestamp;
        protected StockPriceBulkAddEmitter testStockPriceBulkAddEmitter;

        [SetUp]
        protected virtual void SetUp()
        {
            testUtilities = new TestUtilities();
            mockSqlConnectionShim = Substitute.For<ISqlConnectionShim>();
            mockSqlTransactionShim = Substitute.For<ISqlTransactionShim>();
            mockSqlCommandShim = Substitute.For<ISqlCommandShim>();
            testSqlRetryLogicOption = new SqlRetryLogicOption();
            testSqlRetryLogicOption.NumberOfTries = 3;
            connectionRetryActionInvocationParameters = new List<SqlRetryingEventArgs>();
            connectionRetryAction = (Object sender, SqlRetryingEventArgs eventArgs) => { connectionRetryActionInvocationParameters.Add(eventArgs); };
            mockMetricLogger = Substitute.For<IMetricLogger>();
            testTransactionTimestamp = testUtilities.CreateDataTimeFromString("2026-12-06 11:49:33.0000000");
            testStockPriceBulkAddEmitter = new StockPriceBulkAddEmitter(testTransactionTimestamp, 4, mockSqlConnectionShim, mockSqlCommandShim, null, null, testSqlRetryLogicOption, 29, connectionRetryAction, mockMetricLogger);
        }

        [Test]
        public void Persist_ExceptionWhenPersisting()
        {
            const String testTag = "Market";
            const String testDataSource = "Refinitiv";
            DateOnly testDate = testUtilities.CreateDateOnlyFromString("2026-12-11");
            StockPriceGridItem gridItem = new(testTag, testDataSource, testDate, "Hitachi", 5593);
            List<String> capturedSqlParameterNames = new();
            List<SqlDbType> capturedSqlParameterTypes = new();
            List<Object> capturedSqlParameterValues = new();
            testStockPriceBulkAddEmitter.Emit(gridItem);
            Guid testBeginId = Guid.Parse("e3e11c5a-5d54-4f3d-b4ea-de9e46c54627");
            mockMetricLogger.Begin(Arg.Any<GridItemsBulkInsertTime>()).Returns(testBeginId);
            mockSqlCommandShim.AddParameter
            (
                Arg.Any<SqlCommand>(),
                Arg.Do<String>(parameterName => capturedSqlParameterNames.Add(parameterName)),
                Arg.Do<SqlDbType>(parameterType => capturedSqlParameterTypes.Add(parameterType)),
                Arg.Do<Object>(parameterValue => capturedSqlParameterValues.Add(parameterValue))
            );
            SqlException mockSqlException = GetSqlException(2812, "Could not find stored procedure 'BulkInsertStockPricesx'.");
            mockSqlCommandShim.When((shim) => shim.ExecuteNonQuery(Arg.Any<SqlCommand>())).Do((callInfo) => throw mockSqlException);

            var e = Assert.Throws<SqlException>(delegate
            {
                testStockPriceBulkAddEmitter.Flush();
            });

            mockSqlCommandShim.Received(1).ExecuteNonQuery(Arg.Any<SqlCommand>());
            Assert.That(e == mockSqlException);
        }

        [Test]
        public void Persist_DeadlockExceptionWhenPersisting()
        {
            const String testTag = "Market";
            const String testDataSource = "Refinitiv";
            DateOnly testDate = testUtilities.CreateDateOnlyFromString("2026-12-11");
            StockPriceGridItem gridItem = new(testTag, testDataSource, testDate, "Hitachi", 5593);
            List<String> capturedSqlParameterNames = new();
            List<SqlDbType> capturedSqlParameterTypes = new();
            List<Object> capturedSqlParameterValues = new();
            testStockPriceBulkAddEmitter.Emit(gridItem);
            Guid testBeginId = Guid.Parse("e3e11c5a-5d54-4f3d-b4ea-de9e46c54627");
            mockMetricLogger.Begin(Arg.Any<GridItemsBulkInsertTime>()).Returns(testBeginId);
            mockSqlCommandShim.AddParameter
            (
                Arg.Any<SqlCommand>(),
                Arg.Do<String>(parameterName => capturedSqlParameterNames.Add(parameterName)),
                Arg.Do<SqlDbType>(parameterType => capturedSqlParameterTypes.Add(parameterType)),
                Arg.Do<Object>(parameterValue => capturedSqlParameterValues.Add(parameterValue))
            );
            SqlException mockSqlException = GetSqlException(1205, "Transaction (Process ID 123) was deadlocked on lock resources with another process and has been chosen as the deadlock victim. Rerun the transaction.");
            mockSqlCommandShim.When((shim) => shim.ExecuteNonQuery(Arg.Any<SqlCommand>())).Do((callInfo) => throw mockSqlException);

            var e = Assert.Throws<AggregateException>(delegate
            {
                testStockPriceBulkAddEmitter.Flush();
            });

            mockSqlCommandShim.Received(3).ExecuteNonQuery(Arg.Any<SqlCommand>());
            Assert.That(e.Message, Does.StartWith($"The number of deadlock retries has exceeded the maximum of 3 attempt(s)."));
            Assert.That(e.InnerException == mockSqlException);
        }

        [Test]
        public void Persist()
        {
            // Tests the protected Persist() method via publis method Flush() which just calls Persist()

            const String testTag = "Market";
            const String testDataSource = "Refinitiv";
            DateOnly testDate = testUtilities.CreateDateOnlyFromString("2026-12-11");
            StockPriceGridItem gridItem1 = new(testTag, testDataSource, testDate, "Hitachi", 5593);
            StockPriceGridItem gridItem2 = new(testTag, testDataSource, testDate, "Sony", 4091);
            StockPriceGridItem gridItem3 = new(testTag, testDataSource, testDate, "Toyota", 3365);
            List<String> capturedSqlParameterNames = new();
            List<SqlDbType> capturedSqlParameterTypes = new();
            List<Object> capturedSqlParameterValues = new();
            testStockPriceBulkAddEmitter.Emit(gridItem1);
            testStockPriceBulkAddEmitter.Emit(gridItem2);
            testStockPriceBulkAddEmitter.Emit(gridItem3);
            Guid testBeginId = Guid.Parse("e3e11c5a-5d54-4f3d-b4ea-de9e46c54627");
            mockMetricLogger.Begin(Arg.Any<GridItemsBulkInsertTime>()).Returns(testBeginId);
            mockSqlCommandShim.AddParameter
            (
                Arg.Any<SqlCommand>(),
                Arg.Do<String>(parameterName => capturedSqlParameterNames.Add(parameterName)),
                Arg.Do<SqlDbType>(parameterType => capturedSqlParameterTypes.Add(parameterType)),
                Arg.Do<Object>(parameterValue => capturedSqlParameterValues.Add(parameterValue))
            );

            testStockPriceBulkAddEmitter.Flush();

            mockSqlCommandShim.Received(1).SetCommandType(Arg.Any<SqlCommand>(), CommandType.StoredProcedure);
            mockSqlCommandShim.Received(1).SetConnection(Arg.Any<SqlCommand>(), Arg.Any<SqlConnection>());
            mockSqlCommandShim.Received(1).SetTransaction(Arg.Any<SqlCommand>(), Arg.Any<SqlTransaction>());
            mockSqlCommandShim.Received(1).SetCommandTimeout(Arg.Any<SqlCommand>(), 29);
            mockSqlCommandShim.Received(1).ExecuteNonQuery(Arg.Any<SqlCommand>());
            mockMetricLogger.Received(1).Begin(Arg.Any<GridItemsBulkInsertTime>());
            mockMetricLogger.Received(1).End(testBeginId, Arg.Any<GridItemsBulkInsertTime>());
            mockMetricLogger.Received(1).Add(Arg.Any<GridItemsBulkInserted>(), 3);
            Assert.That(capturedSqlParameterNames.Count == 2);
            Assert.That(capturedSqlParameterNames[0] == "@GridItems");
            Assert.That(capturedSqlParameterNames[1] == "@TransactionTimestamp");
            Assert.That(capturedSqlParameterTypes.Count == 2);
            Assert.That(capturedSqlParameterTypes[0] == SqlDbType.Structured);
            Assert.That(capturedSqlParameterTypes[1] == SqlDbType.DateTime2);
            Assert.That(capturedSqlParameterValues.Count == 2);
            Assert.That(capturedSqlParameterValues[0] is DataTable);
            // Note, we can't test the contents of the DataTable here as it get's cleared at the end of the Persist() method execution
            Assert.That(capturedSqlParameterValues[1] is DateTime);
            Assert.That((DateTime)capturedSqlParameterValues[1] == testTransactionTimestamp);
        }

        #region Private/Protected Methods

        // Base of Below courtesy of https://blog.jonathanchannon.com/2014-01-02-unit-testing-with-sqlexception/ (required a few tweaks to get to the pass the right params to SqlError constructor)
        private SqlException GetSqlException(Int32 errorNumber, String errorMessage)
        {
            SqlErrorCollection collection = ConstructObject<SqlErrorCollection>();
            var underlyingException = new Exception("Mock underlying exception");
            SqlError error = ConstructObject<SqlError>(errorNumber, (byte)56, (byte)13, "server name", errorMessage, "proc", 442, 1, underlyingException);

            typeof(SqlErrorCollection)
                .GetMethod("Add", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(collection, new object[] { error });

            var e = typeof(SqlException)
                .GetMethod("CreateException", BindingFlags.NonPublic | BindingFlags.Static, null, CallingConventions.ExplicitThis, new[] { typeof(SqlErrorCollection), typeof(string) }, new ParameterModifier[] { })
                .Invoke(null, new object[] { collection, "11.0.0" }) as SqlException;

            return e;
        }

        private T ConstructObject<T>(params object[] parameters)
        {
            ConstructorInfo constructor = typeof(T).GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)[0];

            return (T)constructor.Invoke(parameters);
        }

        #endregion

        #region Nested Classes

        protected class StockPriceBulkAddEmitter : BulkAddStoredProcedureEmitterBase<StockPriceGridItem>
        {
            #region Base Class Property Implementations

            /// <inheritdoc/>
            protected override String BulkInsertStoredProcedureName
            {
                get
                {
                    return "BulkInsertStockPrices";
                }
            }

            #endregion

            /// <summary>
            /// Initialises a new instance of the PowerGrid.Persistence.SqlServer.UnitTests.BulkAddStoredProcedureEmitterBaseTests+StockPriceBulkAddEmitter class.
            /// </summary>
            /// <param name="transactionTimestamp">The timestamp representing when the objects emitted were either inserted or deleted.</param>
            /// <param name="bufferSizeLimit">The maximum number of <see cref="StockPriceGridItem"/> objects to hold in the buffer.</param>
            /// <param name="sqlConnectionShim">Acts as a <see href="https://en.wikipedia.org/wiki/Shim_(computing)">shim</see> to the <see cref="SqlConnection"/> class.</param>
            /// <param name="sqlCommandShim">Acts as a <see href="https://en.wikipedia.org/wiki/Shim_(computing)">shim</see> to the <see cref="SqlCommand"/> class.</param>
            /// <param name="sqlConnection">The connection to use to insert or delete.</param>
            /// <param name="sqlTransaction">The transaction to use to insert or delete.</param>
            /// <param name="sqlRetryLogicOption">Parameters for retrying when transient errors occur.</param>
            /// <param name="operationTimeout">The timeout in seconds before terminating an operation against the SQL Server database.  A value of 0 indicates no limit.</param>
            /// <param name="connectionRetryAction">The action to invoke if an action is retried due to a transient error.</param>
            /// <param name="metricLogger">The logger for metrics.</param>
            public StockPriceBulkAddEmitter
            (
                DateTime transactionTimestamp,
                Int32 bufferSizeLimit,
                ISqlConnectionShim sqlConnectionShim,
                ISqlCommandShim sqlCommandShim,
                SqlConnection sqlConnection,
                SqlTransaction sqlTransaction,
                SqlRetryLogicOption sqlRetryLogicOption,
                Int32 operationTimeout,
                EventHandler<SqlRetryingEventArgs> connectionRetryAction,
                IMetricLogger metricLogger
            )
                : base(transactionTimestamp, bufferSizeLimit, sqlConnectionShim, sqlCommandShim, sqlConnection, sqlTransaction, sqlRetryLogicOption, operationTimeout, connectionRetryAction, metricLogger)
            {
            }

            #region Private/Protected Methods

            #region Base Class Method Implementations

            /// <inheritdoc/>
            protected override void CopyGridItemToDataRow(DataRow row, StockPriceGridItem gridItem)
            {
                row[gridItemData1ColumnName] = gridItem.Tag;
                row[gridItemData2ColumnName] = gridItem.DataSource;
                row[gridItemData3ColumnName] = gridItem.Date.ToString(transactSql23DateStyle);
                row[gridItemData4ColumnName] = gridItem.Company;
                row[gridItemData5ColumnName] = gridItem.Price.ToString(CultureInfo.InvariantCulture);
            }

            #endregion

            #endregion
        }

        #endregion
    }
}
