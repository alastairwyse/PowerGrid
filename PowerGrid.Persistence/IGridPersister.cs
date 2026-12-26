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
using PowerGrid.Core;
using PowerGrid.Persistence.Models;

namespace PowerGrid.Persistence
{
    /// <summary>
    /// Defines methods to read and write grids from and to persistent storage.
    /// </summary>
    /// <typeparam name="TEntity">The type of data held in each item in the grid.</typeparam>
    /// <typeparam name="TOuterKeyProperties">The <see cref="IGridOuterKeyProperties">outer key properties</see> of the items in the grid.</typeparam>
    /// <typeparam name="TGridItem">The items in the grid (i.e. where each item includes the <see cref="IGridOuterKeyProperties">outer key properties</see>).</typeparam>
    /// <typeparam name="TGridItemPTO">The <see cref="IPersistenceTransferObject">persistence transfer object</see> equivalent of <see cref="TGridItem"/>.</typeparam>
    public interface IGridPersister<TEntity, TCommonKeyProperties, TOuterKeyProperties, TGridItem, TGridItemPTO>
        where TEntity : IGridItem<TEntity>
        where TCommonKeyProperties : IGridCommonKeyProperties
        where TOuterKeyProperties : IGridOuterKeyProperties
        where TGridItem : TEntity, IGridOuterKeyProperties, IGridItem<TGridItem>
        where TGridItemPTO : IGridOuterKeyProperties, TGridItem, IGridItem<TGridItem>, IPersistenceTransferObject
    {
        // TODO: Previously had granular CRUD methods here to deal with individual grid items, but realized that the whole comparison and all resulting updates need to be done in a transaction.
        //   In the future might want to add more granular methods... e.g. just to upsert a collection of grid items, or to delete a collection of grid items.
        //   How to get a grid?  Parameters could be different depending on grid item.
        //   Also need methods to get grid details... should that be a aeparate iterface?
        // TODO: Get methods will return PTO type (ifwshen defined)

        /// <summary>
        /// Writes the specified grid to persistent storage.
        /// </summary>
        /// <param name="gridOuterKeyProperties">The <see cref="IGridOuterKeyProperties">outer key properties</see> of all items in parameter <paramref name="items"/>.</param>
        /// <param name="items">The items to persist.</param>
        /// <param name="persistComparisonStrategy">The strategy/method to use when comparing the specified grid items against any grid items already persisted.</param>
        /// <param name="deleteExistingItems">Whether to (soft) delete all existing items in the grid before persisting.</param>
        /// <returns>A tuple containing: the version number of the written grid, and statistics containing counts of the items persisted.</returns>
        /// <remarks>
        ///   <para>Any existing grid items which are deleted or updated as a result of this method call are 'soft' deleted by end-dating the item's period of validity in the <see href="https://en.wikipedia.org/wiki/Temporal_database">temporal model</see>.</para>
        ///   <para>Setting the <paramref name="deleteExistingItems"/> parameter to 'true' effectively negates the function of the <paramref name="persistComparisonStrategy"/> parameter, always resulting with a result equivalent to setting <paramref name="persistComparisonStrategy"/> to <see cref="PersistComparisonStrategy.Syncronise"/>, but with implications for storage size and performance.  Setting <paramref name="deleteExistingItems"/> to 'true' should be used in cases where the majority of the items in a grid change as compared to the existing grid on each call to Persist(), and results in improved performance in such cases.</para>
        /// </remarks>
        public (Int32 Version, GridComparisonStatistics GridComparisonStatistics) PersistGrid
        (
            TOuterKeyProperties gridOuterKeyProperties, 
            IList<TEntity> items, 
            PersistComparisonStrategy persistComparisonStrategy = PersistComparisonStrategy.Syncronise, 
            Boolean deleteExistingItems = false
        );

        /// <summary>
        /// Retrieve the grid with the specified properties.
        /// </summary>
        /// <param name="gridOuterKeyProperties">The <see cref="IGridOuterKeyProperties">outer key properties</see> of the grid to retrieve.</param>
        /// <param name="version">The version number of the grid to retrieve.</param>
        /// <returns>The items in the grid.</returns>
        public IEnumerable<TGridItemPTO> GetGrid(TOuterKeyProperties gridOuterKeyProperties, Int32 version);

        /// <summary>
        /// Gets details of all the grids stored in persistent storage with the specified key properties.
        /// </summary>
        /// <param name="gridOuterKeyProperties">The key properties of the grids to retrieve the details for.</param>
        /// <returns>A collection of versions and corresponding UTC transaction (creation) timestamps for the grids.</returns>
        public IList<GridVersionAndTransactionTimestamp> GetGridDetails(TOuterKeyProperties gridOuterKeyProperties);

        /// <summary>
        /// Gets details of all the grids stored in persistent storage with the specified common key properties.
        /// </summary>
        /// <param name="gridCommonKeyProperties">The common key properties of the grids to retrieve the details for.</param>
        /// <returns>A collection of tuples containing: outer key properties, and versions and corresponding UTC transaction (creation) timestamps for the grids.</returns>
        public IList<Tuple<TOuterKeyProperties, GridVersionAndTransactionTimestamp>> GetGridDetails(TCommonKeyProperties gridCommonKeyProperties);

        /// <summary>
        /// Soft deletes all items in the latest grid in persistent storage with the specified properties.
        /// </summary>
        /// <param name="gridOuterKeyProperties">The <see cref="IGridOuterKeyProperties">outer key properties</see> of the grid to delete.</param>
        /// <remarks>All items are 'soft' deleted by end-dating the item's period of validity in the <see href="https://en.wikipedia.org/wiki/Temporal_database">temporal model</see>.</remarks>
        public void SoftDeleteLatestGrid(TOuterKeyProperties gridOuterKeyProperties);

        /// <summary>
        /// Hard deletes all grids in persistent storage with the specified properties.
        /// </summary>
        /// <param name="gridOuterKeyProperties">The <see cref="IGridOuterKeyProperties">outer key properties</see> of the grids to delete.</param>
        /// <remarks>All grids are 'hard' deleted by physically removing them from persistent storage.</remarks>
        public void HardDeleteGrids(TOuterKeyProperties gridOuterKeyProperties);

        /// <summary>
        /// Hard deletes all grids in persistent storage with the specified properties.
        /// </summary>
        /// <param name="gridCommonKeyProperties">The common key properties of the grids to delete.</param>
        /// <remarks>All grids are 'hard' deleted by physically removing them from persistent storage.</remarks>
        public void HardDeleteGrids(TCommonKeyProperties gridCommonKeyProperties);
    }
}
