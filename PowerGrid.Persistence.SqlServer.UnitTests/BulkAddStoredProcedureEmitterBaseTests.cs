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
using ApplicationMetrics;
using NSubstitute;
using NUnit.Framework;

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
            testStockPriceBulkAddEmitter = new StockPriceBulkAddEmitter(testTransactionTimestamp, 2, mockSqlConnectionShim, mockSqlCommandShim, null, null, testSqlRetryLogicOption, 0, connectionRetryAction, mockMetricLogger);
        }

        [Test]
        public void Persist_ExceptionWhenPersisting()
        {
            throw new NotImplementedException();
        }

        [Test]
        public void Persist()
        {
            throw new NotImplementedException();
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
