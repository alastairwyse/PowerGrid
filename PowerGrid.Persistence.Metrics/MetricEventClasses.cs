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
using ApplicationMetrics;

namespace PowerGrid.Persistence.Metrics
{
    #pragma warning disable 1591

    /// <summary>
    /// Interval metric which records the time taken to write a grid to persistent storage.
    /// </summary>
    public class GridPersistTime : IntervalMetric
    {
        protected static String staticName = "GridPersistTime";
        protected static String staticDescription = "The time taken to write a grid to persistent storage";

        public GridPersistTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that a grid was written to persistent storage.
    /// </summary>
    public class GridPersisted : CountMetric
    {
        protected static String staticName = "GridPersisted";
        protected static String staticDescription = "A grid was written to persistent storage";

        public GridPersisted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to write a grid to persistent storage in bulk.
    /// </summary>
    public class GridBulkPersistTime : IntervalMetric
    {
        protected static String staticName = "GridBulkPersistTime";
        protected static String staticDescription = "The time taken to write a grid to persistent storage in bulk";

        public GridBulkPersistTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that a grid was written to persistent storage in bulk.
    /// </summary>
    public class GridBulkPersisted : CountMetric
    {
        protected static String staticName = "GridBulkPersisted";
        protected static String staticDescription = "A grid was written to persistent storage in bulk";

        public GridBulkPersisted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Amount metric which records the number of items in a grid designated to be added as a result of a compare operation.
    /// </summary>
    public class ComparedGridItemsAdded : AmountMetric
    {
        protected static String staticName = "ComparedGridItemsAdded";
        protected static String staticDescription = "The number of items in a grid designated to be added as a result of a compare operation";

        public ComparedGridItemsAdded()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Amount metric which records the number of items in a grid designated to be updated as a result of a compare operation.
    /// </summary>
    public class ComparedGridItemsUpdated : AmountMetric
    {
        protected static String staticName = "ComparedGridItemsUpdated";
        protected static String staticDescription = "The number of items in a grid designated to be updated as a result of a compare operation";

        public ComparedGridItemsUpdated()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Amount metric which records the number of items in a grid designated to be deleted as a result of a compare operation.
    /// </summary>
    public class ComparedGridItemsDeleted : AmountMetric
    {
        protected static String staticName = "ComparedGridItemsDeleted";
        protected static String staticDescription = "The number of items in a grid designated to be deleted as a result of a compare operation";

        public ComparedGridItemsDeleted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to retrieve grid details defined by outer key properties from persistent storage.
    /// </summary>
    public class GridDetailsByOuterKeyPropertiesRetrieveTime : IntervalMetric
    {
        protected static String staticName = "GridDetailsByOuterKeyPropertiesRetrieveTime";
        protected static String staticDescription = "The time taken to retrieve grid details defined by outer key properties from persistent storage";

        public GridDetailsByOuterKeyPropertiesRetrieveTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that grid details defined by outer key properties were retrieved from persistent storage.
    /// </summary>
    public class GridDetailsByOuterKeyPropertiesRetrieved : CountMetric
    {
        protected static String staticName = "GridDetailsByOuterKeyPropertiesRetrieved";
        protected static String staticDescription = "Grid details defined by outer key properties were retrieved from persistent storage";

        public GridDetailsByOuterKeyPropertiesRetrieved()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to retrieve grid details defined by common key properties from persistent storage.
    /// </summary>
    public class GridDetailsByCommonKeyPropertiesRetrieveTime : IntervalMetric
    {
        protected static String staticName = "GridDetailsByCommonKeyPropertiesRetrieveTime";
        protected static String staticDescription = "The time taken to retrieve grid details defined by common key properties from persistent storage";

        public GridDetailsByCommonKeyPropertiesRetrieveTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that grid details defined by common key properties were retrieved from persistent storage.
    /// </summary>
    public class GridDetailsByCommonKeyPropertiesRetrieved : CountMetric
    {
        protected static String staticName = "GridDetailsByCommonKeyPropertiesRetrieved";
        protected static String staticDescription = "Grid details defined by common key properties were retrieved from persistent storage";

        public GridDetailsByCommonKeyPropertiesRetrieved()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to soft delete the latest grid defined by outer key properties from persistent storage.
    /// </summary>
    public class LatestGridSoftDeleteTime : IntervalMetric
    {
        protected static String staticName = "LatestGridSoftDeleteTime";
        protected static String staticDescription = "The time taken to soft delete the latest grid defined by outer key properties from persistent storage";

        public LatestGridSoftDeleteTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that the latest grid defined by outer key properties was soft deleted from persistent storage.
    /// </summary>
    public class LatestGridSoftDeleted : CountMetric
    {
        protected static String staticName = "LatestGridSoftDeleted";
        protected static String staticDescription = "The latest grid defined by outer key properties was soft deleted from persistent storage";

        public LatestGridSoftDeleted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to hard delete a set of grids defined by outer key properties from persistent storage.
    /// </summary>
    public class GridsByOuterKeyPropertiesHardDeleteTime : IntervalMetric
    {
        protected static String staticName = "GridsByOuterKeyPropertiesHardDeleteTime";
        protected static String staticDescription = "The time taken to hard delete a set of grids defined by outer key properties from persistent storage";

        public GridsByOuterKeyPropertiesHardDeleteTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that a set of grids defined by outer key properties were deleted from persistent storage.
    /// </summary>
    public class GridsByOuterKeyPropertiesHardDeleted : CountMetric
    {
        protected static String staticName = "GridsByOuterKeyPropertiesHardDeleted";
        protected static String staticDescription = "A set of grids defined by outer key properties were deleted from persistent storage";

        public GridsByOuterKeyPropertiesHardDeleted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to hard delete a set of grids defined by common key properties from persistent storage.
    /// </summary>
    public class GridsByCommonKeyPropertiesHardDeleteTime : IntervalMetric
    {
        protected static String staticName = "GridsByCommonKeyPropertiesHardDeleteTime";
        protected static String staticDescription = "The time taken to hard delete a set of grids defined by common key properties from persistent storage";

        public GridsByCommonKeyPropertiesHardDeleteTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that a set of grids defined by common key properties were deleted from persistent storage.
    /// </summary>
    public class GridsByCommonKeyPropertiesHardDeleted : CountMetric
    {
        protected static String staticName = "GridsByCommonKeyPropertiesHardDeleted";
        protected static String staticDescription = "A set of grids defined by common key properties were deleted from persistent storage";

        public GridsByCommonKeyPropertiesHardDeleted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to retrieve the current maximum grid version and corresponding transaction timestamp from persistent storage.
    /// </summary>
    public class GridMaximumVersionAndTransactionTimestampRetrieveTime : IntervalMetric
    {
        protected static String staticName = "GridMaximumVersionAndTransactionTimestampRetrieveTime";
        protected static String staticDescription = "The time taken to retrieve the current maximum grid version and corresponding transaction timestamp from persistent storage";

        public GridMaximumVersionAndTransactionTimestampRetrieveTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that the current maximum grid version and corresponding transaction timestamp were retrieved from persistent storage.
    /// </summary>
    public class GridMaximumVersionAndTransactionTimestampRetrieved : CountMetric
    {
        protected static String staticName = "GridMaximumVersionAndTransactionTimestampRetrieved";
        protected static String staticDescription = "The current maximum grid version and corresponding transaction timestamp were retrieved from persistent storage";

        public GridMaximumVersionAndTransactionTimestampRetrieved()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to retrieve a grid transaction timestamp from persistent storage.
    /// </summary>
    public class GridTransactionTimestampRetrieveTime : IntervalMetric
    {
        protected static String staticName = "GridTransactionTimestampRetrieveTime";
        protected static String staticDescription = "The time taken to retrieve a grid transaction timestamp from persistent storage";

        public GridTransactionTimestampRetrieveTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that an item was inserted into a grid as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemInserted : CountMetric
    {
        protected static String staticName = "GridItemInserted";
        protected static String staticDescription = "An item was inserted into a grid as part of a PersistGrid() operation";

        public GridItemInserted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to insert an item into a grid as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemInsertTime : IntervalMetric
    {
        protected static String staticName = "GridItemInsertTime";
        protected static String staticDescription = "The time taken to insert an item into a grid as part of a PersistGrid() operation";

        public GridItemInsertTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that an item was updated in a grid as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemUpdated : CountMetric
    {
        protected static String staticName = "GridItemUpdated";
        protected static String staticDescription = "An item was updated in a grid as part of a PersistGrid() operation";

        public GridItemUpdated()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to update an item in a grid as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemUpdateTime : IntervalMetric
    {
        protected static String staticName = "GridItemUpdateTime";
        protected static String staticDescription = "The time taken to update an item in a grid as part of a PersistGrid() operation";

        public GridItemUpdateTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that an item was deleted from a grid as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemDeleted : CountMetric
    {
        protected static String staticName = "GridItemDeleted";
        protected static String staticDescription = "An item was deleted from a grid as part of a PersistGrid() operation";

        public GridItemDeleted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to delete an item from a grid as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemDeleteTime : IntervalMetric
    {
        protected static String staticName = "GridItemDeleteTime";
        protected static String staticDescription = "The time taken to delete an item from a grid as part of a PersistGrid() operation";

        public GridItemDeleteTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Amount metric which records the number of buffered items inserted into grid in bulk as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemsBulkInserted : AmountMetric
    {
        protected static String staticName = "GridItemsBulkInserted";
        protected static String staticDescription = "The number of buffered items inserted into a grid in bulk as part of a PersistGrid() operation";

        public GridItemsBulkInserted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to insert a set of buffered items into a grid in bulk as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemsBulkInsertTime : IntervalMetric
    {
        protected static String staticName = "GridItemsBulkInsertTime";
        protected static String staticDescription = "The time taken to insert a set of buffered items into a grid in bulk as part of a PersistGrid() operation";

        public GridItemsBulkInsertTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Amount metric which records the number of buffered items deleted from a grid in bulk as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemsBulkDeleted : AmountMetric
    {
        protected static String staticName = "GridItemsBulkDeleted";
        protected static String staticDescription = "The number of buffered items deleted from a grid in bulk as part of a PersistGrid() operation";

        public GridItemsBulkDeleted()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to delete a set of buffered items from a grid in bulk as part of a PersistGrid() operation.
    /// </summary>
    public class GridItemsBulkDeleteTime : IntervalMetric
    {
        protected static String staticName = "GridItemsBulkDeleteTime";
        protected static String staticDescription = "The time taken to delete a set of buffered items from a grid in bulk as part of a PersistGrid() operation";

        public GridItemsBulkDeleteTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to retrieve the current maximum grid version from persistent storage.
    /// </summary>
    public class GridMaximumVersionRetrieveTime : IntervalMetric
    {
        protected static String staticName = "GridMaximumVersionRetrieveTime";
        protected static String staticDescription = "The time taken to retrieve the current maximum grid version from persistent storage";

        public GridMaximumVersionRetrieveTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Interval metric which records the time taken to create a grid in persistent storage.
    /// </summary>
    public class GridCreateTime : IntervalMetric
    {
        protected static String staticName = "GridCreateTime";
        protected static String staticDescription = "The time taken to create a grid in persistent storage";

        public GridCreateTime()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    /// <summary>
    /// Count metric which records that a grid was created in persistent storage.
    /// </summary>
    public class GridCreated : CountMetric
    {
        protected static String staticName = "GridCreated";
        protected static String staticDescription = "A grid was created in persistent storage";

        public GridCreated()
        {
            base.name = staticName;
            base.description = staticDescription;
        }
    }

    #pragma warning restore 1591
}
