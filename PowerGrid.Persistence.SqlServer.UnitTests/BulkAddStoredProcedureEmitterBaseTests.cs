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
            connectionRetryActionInvocationParameters = new List<SqlRetryingEventArgs>();
            connectionRetryAction = (Object sender, SqlRetryingEventArgs eventArgs) => { connectionRetryActionInvocationParameters.Add(eventArgs); };
            mockMetricLogger = Substitute.For<IMetricLogger>();
            testTransactionTimestamp = testUtilities.CreateDataTimeFromString("2026-12-06 11:49:33.0000000");
            testStockPriceBulkAddEmitter = new StockPriceBulkAddEmitter(testTransactionTimestamp, 4, mockSqlConnectionShim, mockSqlCommandShim, null, null, testSqlRetryLogicOption, 29, connectionRetryAction, mockMetricLogger);
        }

        [Test]
        public void Persist_ExceptionWhenPersisting()
        {
            throw new NotImplementedException();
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
            List<List<DataRow>> capturedDataRowSqlParameterValues = new();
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
                Arg.Do<Object>(parameterValue =>
                {
                    if (parameterValue is DataTable)
                    {
                        List<DataRow> capturedRows = new();
                        foreach (DataRow currentDataRow in ((DataTable)parameterValue).Rows)
                        {
                            capturedRows.Add(currentDataRow);
                        }
                        capturedDataRowSqlParameterValues.Add(capturedRows);
                    }
                    else
                    {
                        capturedSqlParameterValues.Add(parameterValue);
                    }
                })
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
            Assert.That(capturedSqlParameterValues.Count == 1);
            Assert.That(capturedSqlParameterValues[0] is DateTime);
            Assert.That((DateTime)capturedSqlParameterValues[0] == testTransactionTimestamp);
            Assert.That(capturedDataRowSqlParameterValues.Count == 1);
            Assert.That(capturedDataRowSqlParameterValues[0][0][0] is String);
            Assert.That((String)capturedDataRowSqlParameterValues[0][0][0] == testTag);

        }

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
