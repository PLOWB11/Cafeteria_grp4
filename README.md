
## 04 CAFETERIA MENU CATALOG & DINER SUGGESTION

### 1. LEADER: BERNAL, ROLAND 
2. BERBON, PAOLO
3. GARDE, CIAN HARLLEM
4. NOYNAY, AARON JESS
5. ODTOHAN, RENEIL


| **LANGUAGE**| C# |
| ---------|--------|
| **DATABASE**| MongoDb |


**Members Roles** 
| **Dashboard Page** | BERBON, PAOLO |
| ----------- | ----------- |
| **Menu Catalog Page** | GARDE, CIAN HARLLEM |
| **Diner Suggestion Page** | ODTOHAN, RENEIL |
| **Food Favorite Page** | NOYNAY, AARON JESS|

| **to install:** |
|-----------------|
**git clone https://github.com/PLOWB11/Cafeteria_grp4.git**

### MongoDB Atlas image storage

The SQL cart and MongoDB image upload are separate operations. Clicking **Add to
Cart** writes the cart row to SQL and then uploads the selected image to the
GridFS bucket named `foodImages`; checkout is not required. The upload creates
these GridFS collections in the configured database:

- `foodImages.files`
- `foodImages.chunks`

Before starting the application from Visual Studio, configure these environment
variables for the Visual Studio process (restart Visual Studio after using
`setx`):

- `CAFETERIA_MONGODB_CONNECTION_STRING` — the Atlas `mongodb+srv://...` connection string
- `CAFETERIA_MONGODB_DATABASE` — optional; defaults to `Cafeteria_Unstructured`

If the upload fails, the catalog now displays the reason instead of implying
that MongoDB was updated. In Atlas Data Explorer, open the **Data** view, expand
**Cluster0**, and select the configured database; **My Queries** is not the
database/collection browser.


**Home Page**
<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/66ac36ba-4eda-49cd-853c-d0e55478cdae" />

**Cafeteria Menu's Page**
<img width="1917" height="1077" alt="image" src="https://github.com/user-attachments/assets/c54f3d1c-f5c8-4587-ba6c-e610947d3632" />

**Diner Suggestion Page**
<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/c91f14b8-c365-4b84-8fdd-13110a25a715" />

**MyCart Page**
<img width="1917" height="1077" alt="image" src="https://github.com/user-attachments/assets/61e31db2-9218-4f6c-a1ab-addc47e362ea" />

**Favorites Page**
<img width="1917" height="1072" alt="image" src="https://github.com/user-attachments/assets/2a07ce2a-bfb9-41f8-83c8-202802d92600" />

