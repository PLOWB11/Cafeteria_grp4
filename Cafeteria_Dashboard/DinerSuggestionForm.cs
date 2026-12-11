using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Cafeteria_Dashboard.Database;

namespace Cafeteria_Dashboard
{
    public partial class DinnerSuggestionForm : Form
    {
        private static readonly Dictionary<string, string> foodDescriptions = new(StringComparer.OrdinalIgnoreCase)
        {
            ["bacon and eggs"] = "Food Description: A classic breakfast plate of crisp bacon strips served with eggs fried, scrambled or poached to preference.\r\nIngredients: Bacon (pork, salt, sugar, curing agents), eggs, butter or oil, salt, pepper.\r\nDietary Restrictions: Contains egg. Contains pork (not suitable for halal, kosher or vegetarian diets). High in sodium and saturated fat, so people with high blood pressure or heart disease should limit it.\r\nFood Safety Notice: Cook eggs until the whites and yolks are firm, especially for young children, pregnant women, older adults and people with weak immune systems (Salmonella risk). Cook bacon until fully done and crisp.\r\nNutritional Information: About 330 kcal; 25 g fat; 20 g protein; 1 g carbohydrate; 700 mg sodium (2 eggs and 3 strips of bacon).",
            ["bagels"] = "Food Description: A dense, chewy ring-shaped bread that is boiled and then baked, served plain or toasted, often with cream cheese or butter.\r\nIngredients: Wheat flour, water, yeast, salt, malt or sugar. Toppings may include sesame or poppy seeds and cream cheese.\r\nDietary Restrictions: Contains wheat and gluten (not suitable for celiac disease). May contain sesame. Cream cheese contains milk.\r\nFood Safety Notice: Store in a dry, airtight container. Discard if any mold appears. Refrigerate bagels with cream cheese or other perishable spreads.\r\nNutritional Information: About 270 kcal; 1.5 g fat; 56 g carbohydrate; 11 g protein; 3 g fiber; 440 mg sodium (1 medium plain bagel).",
            ["breakfast sandwich"] = "Food Description: A warm sandwich of egg and cheese, usually with sausage, bacon or ham, on an English muffin, biscuit or bagel.\r\nIngredients: Bread (muffin, biscuit or bagel), egg, cheese, sausage, bacon or ham, butter.\r\nDietary Restrictions: Contains egg, milk, wheat and gluten. Usually contains pork. High in sodium and saturated fat.\r\nFood Safety Notice: Cook eggs and meat thoroughly (sausage to 160°F / 71°C). Reheat leftovers to 165°F (74°C). Do not leave at room temperature for more than 2 hours.\r\nNutritional Information: About 450 kcal; 26 g fat; 30 g carbohydrate; 20 g protein; 900 mg sodium (1 sandwich, varies by filling).",
            ["french toast"] = "Food Description: Slices of bread soaked in an egg-and-milk custard and pan-fried until golden, served with syrup, butter, powdered sugar or fruit.\r\nIngredients: Bread, eggs, milk, cinnamon, vanilla, sugar, butter. Maple syrup or toppings are served on the side.\r\nDietary Restrictions: Contains egg, milk, wheat and gluten. High in sugar when served with syrup, so people with diabetes should watch portions.\r\nFood Safety Notice: Cook until the custard is fully set and no longer wet (about 160°F / 71°C inside). Do not reuse the egg mixture.\r\nNutritional Information: About 320 kcal; 12 g fat; 36 g carbohydrate; 10 g protein; 7 g sugar before syrup (2 slices).",
            ["hash browns"] = "Food Description: Shredded or diced potatoes fried until crisp and golden outside and soft inside.\r\nIngredients: Potatoes, vegetable oil, salt, sometimes onion. Frozen versions may contain flour or starch.\r\nDietary Restrictions: Usually vegan and gluten-free, but check frozen or restaurant versions for wheat, dairy or fryer cross-contact. High in fat and sodium.\r\nFood Safety Notice: Discard potatoes that are green or sprouting. Fry at a safe oil temperature and avoid over-browning to limit acrylamide. Refrigerate leftovers within 2 hours.\r\nNutritional Information: About 140 kcal; 8 g fat; 16 g carbohydrate; 1.5 g protein; 310 mg sodium (1 patty, about 70 g).",
            ["oatmeal"] = "Food Description: A warm porridge of rolled or steel-cut oats simmered in water or milk, topped with fruit, nuts, honey or brown sugar.\r\nIngredients: Oats, water or milk, salt. Optional toppings: fruit, nuts, honey, cinnamon.\r\nDietary Restrictions: Oats are often cross-contaminated with gluten, so people with celiac disease need certified gluten-free oats. Contains milk if made with milk. Toppings may contain nuts.\r\nFood Safety Notice: Cook until soft and heated through. Refrigerate leftovers within 2 hours and reheat until steaming hot. Do not give honey to infants under 1 year.\r\nNutritional Information: About 160 kcal; 3 g fat; 28 g carbohydrate; 6 g protein; 4 g fiber; 115 mg sodium (1 cup cooked in water).",
            ["pancakes"] = "Food Description: Fluffy round cakes cooked on a griddle from a simple batter, stacked and served with butter, syrup or fruit.\r\nIngredients: Flour, milk, eggs, baking powder, sugar, butter or oil, salt.\r\nDietary Restrictions: Contains wheat and gluten, egg and milk. Syrup adds a lot of sugar.\r\nFood Safety Notice: Cook until the centers are set. Do not taste raw batter (raw flour and egg can carry bacteria). Refrigerate or freeze leftovers.\r\nNutritional Information: About 280 kcal; 9 g fat; 42 g carbohydrate; 8 g protein; 600 mg sodium (3 medium pancakes, no syrup).",
            ["sausage"] = "Food Description: Seasoned ground meat, usually pork, formed into links or patties and cooked until browned.\r\nIngredients: Ground pork, salt, sage, pepper and other spices, fat. Links use a casing. Some contain fillers such as wheat, soy or dairy.\r\nDietary Restrictions: Usually contains pork (not suitable for halal, kosher or vegetarian diets). High in sodium and saturated fat. Check for wheat, soy or milk fillers.\r\nFood Safety Notice: Cook pork or beef sausage to 160°F (71°C) and poultry sausage to 165°F (74°C). Keep raw sausage refrigerated and separate from ready-to-eat foods.\r\nNutritional Information: About 190 kcal; 16 g fat; 1 g carbohydrate; 10 g protein; 480 mg sodium (2 links).",
            ["scarambled eggs"] = "Food Description: Eggs whisked and gently cooked in butter or oil, stirred into soft, fluffy curds.\r\nIngredients: Eggs, butter or oil, salt, pepper, sometimes milk or cream.\r\nDietary Restrictions: Contains egg. Contains milk if made with butter, milk or cream. Eggs are high in cholesterol, so people with certain heart conditions may need to limit them.\r\nFood Safety Notice: Cook until firm with no liquid egg remaining, especially when serving children, pregnant women, older adults or immunocompromised people. Refrigerate leftovers promptly.\r\nNutritional Information: About 180 kcal; 14 g fat; 2 g carbohydrate; 13 g protein; 340 mg sodium (2 large eggs).",
            ["waffles"] = "Food Description: Batter cakes baked in a grid-patterned iron until crisp outside and fluffy inside, served with syrup, butter, fruit or whipped cream.\r\nIngredients: Flour, eggs, milk, butter or oil, baking powder, sugar, salt, vanilla.\r\nDietary Restrictions: Contains wheat and gluten, egg and milk. Toppings add sugar.\r\nFood Safety Notice: Cook until golden and set. Do not eat raw batter. Reheat frozen waffles until hot. Clean the waffle iron to prevent residue buildup.\r\nNutritional Information: About 220 kcal; 11 g fat; 25 g carbohydrate; 6 g protein; 400 mg sodium (1 round waffle, about 75 g).",
            ["apple pie"] = "Food Description: A pastry crust filled with sweet, cinnamon-spiced apples and baked until golden, often with a lattice or full top crust.\r\nIngredients: Flour, butter or shortening, apples, sugar, cinnamon, lemon juice, cornstarch, salt.\r\nDietary Restrictions: Contains wheat and gluten and usually milk (butter). High in sugar, so people with diabetes should watch portions.\r\nFood Safety Notice: Let the pie cool before slicing. Keep at room temperature for up to 2 days, then refrigerate.\r\nNutritional Information: About 300 kcal; 14 g fat; 43 g carbohydrate; 2 g protein; 270 mg sodium (1 slice, 1/8 of a 9-inch pie).",
            ["brownies"] = "Food Description: Dense, fudgy chocolate squares baked in a pan, sometimes with nuts or chocolate chunks.\r\nIngredients: Butter, sugar, eggs, cocoa or chocolate, flour, vanilla, salt. Optional nuts.\r\nDietary Restrictions: Contains wheat and gluten, egg, milk and soy (in chocolate). May contain nuts or traces of nuts. Contains caffeine and a lot of sugar.\r\nFood Safety Notice: Do not eat raw batter (raw egg and flour). Label brownies containing nuts clearly for people with allergies. Store airtight.\r\nNutritional Information: About 230 kcal; 12 g fat; 30 g carbohydrate; 3 g protein; 20 g sugar (1 square, about 56 g).",
            ["chocolate cake"] = "Food Description: A moist, rich cake flavored with cocoa, layered or baked in a sheet and covered with chocolate frosting or buttercream.\r\nIngredients: Flour, sugar, cocoa, eggs, butter or oil, milk, baking powder or soda, vanilla, frosting.\r\nDietary Restrictions: Contains wheat and gluten, egg, milk and often soy. High in sugar.\r\nFood Safety Notice: Do not eat raw batter. Refrigerate cakes with cream, custard or other perishable frosting or filling. Keep covered.\r\nNutritional Information: About 370 kcal; 16 g fat; 53 g carbohydrate; 4 g protein; 40 g sugar (1 frosted slice, about 95 g).",
            ["cookies"] = "Food Description: Small baked sweet treats, such as chocolate chip, that can be crisp or chewy.\r\nIngredients: Flour, butter, white and brown sugar, eggs, baking soda, vanilla, chocolate chips, salt.\r\nDietary Restrictions: Contains wheat and gluten, egg, milk and soy. Some varieties contain nuts. High in sugar.\r\nFood Safety Notice: Do not eat raw cookie dough (raw egg and flour). Store in an airtight container. Check labels for nut warnings.\r\nNutritional Information: About 140 kcal; 7 g fat; 19 g carbohydrate; 1.5 g protein; 100 mg sodium (1 medium cookie, about 30 g).",
            ["donuts"] = "Food Description: Fried or baked rings of sweet dough, glazed, frosted, sugared or filled.\r\nIngredients: Flour, yeast or baking powder, sugar, milk, eggs, frying oil, glaze (sugar, water), sometimes sprinkles or filling.\r\nDietary Restrictions: Contains wheat and gluten, egg and milk. High in sugar and fat. Fried versions may contain trans fats.\r\nFood Safety Notice: Eat fresh, ideally within a day. Refrigerate cream- or custard-filled donuts. Take care with hot oil when frying at home.\r\nNutritional Information: About 250 kcal; 14 g fat; 29 g carbohydrate; 3 g protein; 12 g sugar (1 glazed donut, about 60 g).",
            ["ice cream"] = "Food Description: A frozen, churned dessert made from cream, milk, sugar and flavorings.\r\nIngredients: Cream, milk, sugar, sometimes egg yolks, vanilla or other flavors, stabilizers.\r\nDietary Restrictions: Contains milk (not suitable for dairy allergy; may trigger lactose intolerance). May contain egg, soy or nuts. High in sugar.\r\nFood Safety Notice: Keep frozen at 0°F (-18°C) or colder. Do not refreeze melted ice cream. Homemade versions should use pasteurized eggs and dairy. Use clean scoops.\r\nNutritional Information: About 140 kcal; 7 g fat; 16 g carbohydrate; 2 g protein; 14 g sugar (1/2 cup, vanilla).",
            ["pudding"] = "Food Description: A smooth, creamy chilled dessert thickened with cornstarch or eggs, in flavors such as chocolate or vanilla.\r\nIngredients: Milk, sugar, cornstarch, egg yolks (in some), cocoa or vanilla, butter, salt.\r\nDietary Restrictions: Contains milk. May contain egg. High in sugar.\r\nFood Safety Notice: Keep refrigerated and eat within 3 to 4 days. Cool quickly after cooking. Discard if left out for more than 2 hours.\r\nNutritional Information: About 150 kcal; 4 g fat; 26 g carbohydrate; 4 g protein; 22 g sugar (1/2 cup, chocolate).",
            ["baked lasagna"] = "Food Description: Layers of pasta sheets, meat or vegetable sauce, creamy cheese and tomato sauce, baked until bubbling and golden.\r\nIngredients: Lasagna noodles, ground beef (or vegetables), tomato sauce, ricotta, mozzarella, Parmesan, onion, garlic, herbs, egg.\r\nDietary Restrictions: Contains wheat and gluten, milk and egg. Usually contains beef or pork unless made meatless. High in sodium and saturated fat.\r\nFood Safety Notice: Bake until the center reaches 160°F (71°C) for meat versions. Refrigerate leftovers within 2 hours and reheat to 165°F (74°C).\r\nNutritional Information: About 400 kcal; 20 g fat; 33 g carbohydrate; 25 g protein; 800 mg sodium (1 piece, about 250 g).",
            ["baked salmon"] = "Food Description: A salmon fillet baked with olive oil, lemon, garlic and herbs until flaky and tender.\r\nIngredients: Salmon fillet, olive oil, lemon, garlic, salt, pepper, herbs such as dill.\r\nDietary Restrictions: Contains fish (not suitable for fish allergy, vegetarian or vegan diets). Rich in omega-3 fats.\r\nFood Safety Notice: Cook to an internal temperature of 145°F (63°C). Pregnant women and other vulnerable groups should avoid undercooked fish. Keep refrigerated and eat within 1 to 2 days. Check for pin bones.\r\nNutritional Information: About 350 kcal; 22 g fat; 0 g carbohydrate; 36 g protein; 90 mg sodium (1 fillet, about 170 g).",
            ["bbq ribs"] = "Food Description: Slow-cooked pork ribs coated in a spice rub and brushed with sweet, smoky barbecue sauce until tender.\r\nIngredients: Pork ribs, spice rub (paprika, brown sugar, garlic powder, salt, pepper), barbecue sauce (tomato, vinegar, sugar, molasses, spices).\r\nDietary Restrictions: Contains pork (not suitable for halal, kosher or vegetarian diets). Sauce is high in sugar and sodium and may contain soy or wheat (for example from Worcestershire sauce).\r\nFood Safety Notice: Cook until tender and at least 145°F (63°C) (ribs are usually cooked well above this). Avoid heavy charring when grilling. Keep raw meat separate. Refrigerate leftovers within 2 hours.\r\nNutritional Information: About 550 kcal; 38 g fat; 20 g carbohydrate; 32 g protein; 900 mg sodium (3 to 4 ribs with sauce).",
            ["chicken alfredo"] = "Food Description: Fettuccine pasta tossed in a rich sauce of butter, cream and Parmesan, topped with sliced chicken.\r\nIngredients: Fettuccine, chicken breast, butter, heavy cream, Parmesan, garlic, salt, pepper, parsley.\r\nDietary Restrictions: Contains wheat and gluten, milk and often egg (in fresh pasta). Very high in saturated fat.\r\nFood Safety Notice: Cook chicken to 165°F (74°C). Refrigerate leftovers within 2 hours and reheat until steaming hot, since cream sauces spoil quickly.\r\nNutritional Information: About 700 kcal; 38 g fat; 55 g carbohydrate; 38 g protein; 900 mg sodium (1 plate, about 350 g).",
            ["grilled steak"] = "Food Description: A cut of beef such as ribeye or sirloin, seasoned and seared over high heat to the desired doneness.\r\nIngredients: Beef steak, salt, pepper, oil or butter, garlic, herbs.\r\nDietary Restrictions: Contains beef (not suitable for vegetarian or some religious diets). Red meat that is high in saturated fat.\r\nFood Safety Notice: Cook whole cuts to 145°F (63°C) and rest for 3 minutes. Rare or medium-rare steaks carry a higher risk for pregnant women, young children, older adults and immunocompromised people. Use clean plates and utensils for cooked meat.\r\nNutritional Information: About 300 kcal; 14 g fat; 0 g carbohydrate; 42 g protein; 110 mg sodium (6 oz sirloin, cooked).",
            ["grilled vegetables"] = "Food Description: Seasonal vegetables such as zucchini, bell peppers, eggplant, onions and mushrooms, grilled until tender and lightly charred.\r\nIngredients: Mixed vegetables, olive oil, salt, pepper, garlic, herbs, sometimes balsamic vinegar.\r\nDietary Restrictions: Generally vegan, gluten-free and dairy-free. Onions and mushrooms are high in FODMAPs, and peppers and eggplant are nightshades, which may bother sensitive people.\r\nFood Safety Notice: Wash vegetables well before cooking. Avoid heavy charring. Refrigerate leftovers within 2 hours.\r\nNutritional Information: About 90 kcal; 5 g fat; 11 g carbohydrate; 3 g protein; 4 g fiber; 150 mg sodium (1 cup).",
            ["mashed potatoes"] = "Food Description: Boiled potatoes mashed with butter, milk or cream and salt until smooth and fluffy.\r\nIngredients: Potatoes, butter, milk or cream, salt, pepper.\r\nDietary Restrictions: Contains milk (not vegan unless substituted). Naturally gluten-free.\r\nFood Safety Notice: Do not leave at room temperature for more than 2 hours. Reheat to 165°F (74°C). Discard green or sprouting potatoes.\r\nNutritional Information: About 240 kcal; 9 g fat; 35 g carbohydrate; 4 g protein; 600 mg sodium (1 cup).",
            ["pork chops"] = "Food Description: Bone-in or boneless cuts from the pork loin, pan-seared, grilled or baked.\r\nIngredients: Pork chop, salt, pepper, garlic, oil or butter, herbs such as thyme.\r\nDietary Restrictions: Contains pork (not suitable for halal, kosher or vegetarian diets). Some store-bought chops are brined and higher in sodium.\r\nFood Safety Notice: Cook to 145°F (63°C) and rest for 3 minutes. Keep raw juices away from other foods. Refrigerate leftovers within 2 hours.\r\nNutritional Information: About 290 kcal; 15 g fat; 0 g carbohydrate; 35 g protein; 100 mg sodium (1 chop, about 150 g cooked).",
            ["roast beef"] = "Food Description: A large cut of beef, such as top round or sirloin, slow-roasted and thinly sliced, often served with gravy.\r\nIngredients: Beef roast, salt, pepper, garlic, herbs, oil. Gravy: pan drippings, flour or starch, broth.\r\nDietary Restrictions: Contains beef. Gravy may contain wheat. Can be high in sodium.\r\nFood Safety Notice: Cook whole roasts to at least 145°F (63°C) and rest for 3 minutes. Carve with clean utensils. Refrigerate leftovers within 2 hours and reheat to 165°F (74°C).\r\nNutritional Information: About 220 kcal; 9 g fat; 0 g carbohydrate; 33 g protein; 70 mg sodium (4 oz, sliced, no gravy).",
            ["roasted chicken"] = "Food Description: A whole chicken or pieces roasted until the skin is crisp and golden and the meat is juicy.\r\nIngredients: Whole chicken, olive oil or butter, salt, pepper, garlic, herbs, lemon.\r\nDietary Restrictions: Contains poultry. Skin adds fat. Butter-based versions contain milk.\r\nFood Safety Notice: Cook to 165°F (74°C) in the thickest part of the thigh and breast. Do not wash raw chicken. Use separate boards and utensils for raw chicken. Refrigerate leftovers within 2 hours.\r\nNutritional Information: About 280 kcal; 16 g fat; 0 g carbohydrate; 32 g protein; 90 mg sodium (about 4.5 oz of meat with skin).",
            ["cheeseburger"] = "Food Description: A grilled or pan-fried ground beef patty topped with melted cheese and served in a bun with lettuce, tomato, onion, pickles and condiments.\r\nIngredients: Ground beef, cheese, bun (wheat flour, yeast, sometimes sesame), lettuce, tomato, onion, pickles, ketchup, mustard, mayonnaise.\r\nDietary Restrictions: Contains beef, wheat and gluten, milk, egg (mayonnaise) and possibly sesame, soy and mustard. High in sodium and saturated fat.\r\nFood Safety Notice: Cook ground beef to 160°F (71°C) with no pink remaining (E. coli risk). Keep cold toppings refrigerated. Do not leave at room temperature for more than 2 hours.\r\nNutritional Information: About 520 kcal; 28 g fat; 40 g carbohydrate; 28 g protein; 1,000 mg sodium (1 single cheeseburger).",
            ["chicken nuggets"] = "Food Description: Bite-sized pieces of breaded chicken, fried or baked until crisp, served with dipping sauces.\r\nIngredients: Chicken meat, wheat flour and breading, starch, oil, salt, spices. Some contain milk or egg.\r\nDietary Restrictions: Contains wheat and gluten, and often egg, soy or milk. Processed and fairly high in sodium.\r\nFood Safety Notice: Cook to 165°F (74°C). Follow package directions for frozen nuggets. Small pieces can be a choking hazard for young children.\r\nNutritional Information: About 270 kcal; 17 g fat; 16 g carbohydrate; 14 g protein; 540 mg sodium (6 pieces, about 100 g).",
            ["chicken sandwich"] = "Food Description: A breaded fried (or grilled) chicken fillet in a bun with lettuce, pickles and sauce.\r\nIngredients: Chicken breast, wheat bun, flour and breading, oil, lettuce, tomato, pickles, mayonnaise or sauce.\r\nDietary Restrictions: Contains poultry, wheat and gluten, egg and often milk and soy. High in sodium.\r\nFood Safety Notice: Cook chicken to 165°F (74°C). Keep cold toppings refrigerated until serving. Do not leave out for more than 2 hours.\r\nNutritional Information: About 450 kcal; 20 g fat; 42 g carbohydrate; 28 g protein; 1,000 mg sodium (1 sandwich).",
            ["fish and chips"] = "Food Description: Battered, deep-fried white fish such as cod or haddock served with thick-cut fried potatoes, tartar sauce and malt vinegar.\r\nIngredients: White fish fillet, flour, batter (beer or sparkling water, baking powder), potatoes, frying oil, salt. Tartar sauce: mayonnaise, pickles, capers.\r\nDietary Restrictions: Contains fish, wheat and gluten (beer batter may contain barley) and egg (tartar sauce). High in fat and calories.\r\nFood Safety Notice: Cook fish to 145°F (63°C). Check for bones. Eat soon after frying while hot. Do not reuse frying oil too many times.\r\nNutritional Information: About 800 kcal; 45 g fat; 80 g carbohydrate; 30 g protein; 1,100 mg sodium (1 standard serving).",
            ["fried chicken"] = "Food Description: Chicken pieces coated in seasoned flour or batter and fried until crispy and golden.\r\nIngredients: Chicken, flour, buttermilk or egg, spices (paprika, garlic, pepper), salt, frying oil.\r\nDietary Restrictions: Contains poultry, wheat and gluten, and often milk (buttermilk) and egg. High in fat and sodium.\r\nFood Safety Notice: Cook to 165°F (74°C) at the thickest part, with the oil at about 350°F (175°C). Do not leave at room temperature for more than 2 hours. Refrigerate leftovers.\r\nNutritional Information: About 330 kcal; 20 g fat; 11 g carbohydrate; 28 g protein; 600 mg sodium (1 thigh or breast piece).",
            ["grilled cheese sandwich"] = "Food Description: Slices of bread with melted cheese inside, buttered and toasted until golden and crisp.\r\nIngredients: Bread, cheddar or American cheese, butter.\r\nDietary Restrictions: Contains wheat and gluten and milk. Some cheeses use animal rennet, which matters for strict vegetarians.\r\nFood Safety Notice: Heat until the cheese is fully melted. The melted cheese can be very hot, so let it cool briefly. Refrigerate leftovers.\r\nNutritional Information: About 400 kcal; 24 g fat; 30 g carbohydrate; 15 g protein; 800 mg sodium (1 sandwich).",
            ["hotdogs"] = "Food Description: A cooked sausage, such as beef, pork, chicken or turkey, served in a soft bun with mustard, ketchup, relish or other toppings.\r\nIngredients: Hot dog sausage (meat, salt, spices, curing agents), bun (wheat flour, yeast), condiments.\r\nDietary Restrictions: Contains wheat and gluten. May contain pork, beef, milk, soy or mustard. Processed meat that is high in sodium and preservatives.\r\nFood Safety Notice: Heat until steaming hot (165°F / 74°C), especially for pregnant women, older adults and immunocompromised people (Listeria risk). Cut lengthwise for children under 4 to prevent choking.\r\nNutritional Information: About 290 kcal; 17 g fat; 24 g carbohydrate; 10 g protein; 800 mg sodium (1 hot dog with bun).",
            ["macaroni and cheese"] = "Food Description: Elbow macaroni in a creamy cheese sauce, made on the stove or baked with a crumb topping.\r\nIngredients: Elbow macaroni, cheddar cheese, milk, butter, flour, salt, pepper, sometimes breadcrumbs.\r\nDietary Restrictions: Contains wheat and gluten and milk. May contain egg. High in saturated fat and sodium.\r\nFood Safety Notice: Refrigerate within 2 hours. Reheat to 165°F (74°C) and stir well. Eat leftovers within 3 to 4 days.\r\nNutritional Information: About 380 kcal; 17 g fat; 40 g carbohydrate; 15 g protein; 800 mg sodium (1 cup).",
            ["meatloaf"] = "Food Description: A baked loaf of ground beef mixed with breadcrumbs, egg and onion, usually glazed with ketchup.\r\nIngredients: Ground beef, breadcrumbs, egg, onion, milk, ketchup, Worcestershire sauce, salt, pepper.\r\nDietary Restrictions: Contains beef, wheat and gluten, egg and milk. Worcestershire sauce may contain fish (anchovies).\r\nFood Safety Notice: Cook to an internal temperature of 160°F (71°C). Refrigerate leftovers within 2 hours and reheat to 165°F (74°C).\r\nNutritional Information: About 300 kcal; 19 g fat; 12 g carbohydrate; 22 g protein; 550 mg sodium (1 slice, about 150 g).",
            ["spaghetti"] = "Food Description: Long, thin pasta served with tomato sauce (marinara or meat sauce) and often topped with Parmesan.\r\nIngredients: Spaghetti (durum wheat semolina), tomatoes, garlic, onion, olive oil, herbs. Meat sauce adds ground beef. Parmesan on top.\r\nDietary Restrictions: Contains wheat and gluten. Meat sauce contains beef or pork. Parmesan contains milk. Fresh pasta may contain egg.\r\nFood Safety Notice: Refrigerate cooked pasta within 2 hours (Bacillus cereus risk). Reheat to 165°F (74°C). Cook meat sauce to 160°F (71°C).\r\nNutritional Information: About 450 kcal; 12 g fat; 62 g carbohydrate; 22 g protein; 600 mg sodium (1.5 cups with meat sauce).",
            ["chicken wings"] = "Food Description: Chicken wing sections fried or baked and tossed in sauce such as buffalo, barbecue or garlic Parmesan.\r\nIngredients: Chicken wings, oil, salt, pepper, sauce (hot sauce, butter, vinegar), usually served with ranch or blue cheese dip.\r\nDietary Restrictions: Contains poultry. Dips and butter contain milk and egg. Some sauces and coatings contain wheat or soy. Spicy sauces may aggravate acid reflux.\r\nFood Safety Notice: Cook to 165°F (74°C), and check near the joint and bone. Wash hands after handling raw wings. Refrigerate leftovers within 2 hours.\r\nNutritional Information: About 480 kcal; 33 g fat; 3 g carbohydrate; 40 g protein; 1,100 mg sodium (6 sauced wings).",
            ["corn dogs"] = "Food Description: A hot dog on a stick, dipped in cornmeal batter and deep-fried until golden.\r\nIngredients: Hot dog, cornmeal, flour, egg, milk, sugar, baking powder, oil, salt. Served with mustard or ketchup.\r\nDietary Restrictions: Contains wheat and gluten, egg and milk. Contains pork or beef. Processed and fried, so high in fat and sodium.\r\nFood Safety Notice: Heat to 165°F (74°C) in the center. Follow package directions for frozen corn dogs. Take care with hot oil. Remove the stick before giving to small children.\r\nNutritional Information: About 300 kcal; 18 g fat; 28 g carbohydrate; 8 g protein; 750 mg sodium (1 corn dog).",
            ["french fries"] = "Food Description: Potato strips deep-fried until golden and crisp and seasoned with salt.\r\nIngredients: Potatoes, vegetable oil, salt.\r\nDietary Restrictions: Usually vegan and gluten-free, but fryers may be shared with wheat, fish or chicken products, and some frozen fries have coatings with wheat or milk. High in fat and sodium.\r\nFood Safety Notice: Discard green or sprouting potatoes. Avoid over-browning to limit acrylamide. Eat while hot, and take care with hot oil when frying at home.\r\nNutritional Information: About 365 kcal; 17 g fat; 48 g carbohydrate; 4 g protein; 250 mg sodium (medium serving, about 115 g).",
            ["mozzarella sticks"] = "Food Description: Sticks of mozzarella cheese coated in breadcrumbs and fried until crisp, served with marinara sauce.\r\nIngredients: Mozzarella cheese, flour, egg, breadcrumbs, spices, frying oil. Served with marinara sauce.\r\nDietary Restrictions: Contains milk, egg, wheat and gluten, and often soy. May not be suitable for strict vegetarians (rennet).\r\nFood Safety Notice: Serve hot, but warn that the melted cheese inside is very hot. Cook according to package directions. Do not leave at room temperature for more than 2 hours.\r\nNutritional Information: About 280 kcal; 16 g fat; 22 g carbohydrate; 14 g protein; 650 mg sodium (3 sticks).",
            ["nachos"] = "Food Description: Crisp tortilla chips topped with melted cheese, beans, jalapeños, salsa and other toppings such as sour cream, guacamole or ground meat.\r\nIngredients: Corn tortilla chips, cheese, beans, jalapeños, tomatoes, onion, salsa, sour cream, guacamole, optional ground meat.\r\nDietary Restrictions: Contains milk (cheese, sour cream). Corn chips are usually gluten-free but check for cross-contact. May be spicy. High in sodium and fat.\r\nFood Safety Notice: Keep cold toppings such as sour cream and guacamole refrigerated, and discard nachos left at room temperature for more than 2 hours. Hot cheese sauce should be held at 135°F (57°C) or hotter.\r\nNutritional Information: About 550 kcal; 30 g fat; 55 g carbohydrate; 17 g protein; 900 mg sodium (1 plate, about 250 g).",
            ["onion rings"] = "Food Description: Onion slices dipped in batter or breadcrumbs and fried until crisp.\r\nIngredients: Onions, flour, milk or egg, baking powder, spices, frying oil, salt.\r\nDietary Restrictions: Contains wheat and gluten and often milk or egg. Usually vegetarian. High in fat.\r\nFood Safety Notice: Pat onions dry before frying and use oil at a safe temperature. Serve hot. Refrigerate leftovers.\r\nNutritional Information: About 330 kcal; 19 g fat; 36 g carbohydrate; 4 g protein; 450 mg sodium (about 10 rings, 100 g).",
            ["popcorn chicken"] = "Food Description: Small, crispy bite-sized pieces of breaded and seasoned fried chicken.\r\nIngredients: Chicken, wheat flour, spices, frying oil, salt. May contain egg or milk in the breading.\r\nDietary Restrictions: Contains poultry, wheat and gluten, and often egg, milk and soy. Fried and high in sodium.\r\nFood Safety Notice: Cook to 165°F (74°C). The small pieces are a choking hazard for young children. Refrigerate leftovers within 2 hours.\r\nNutritional Information: About 290 kcal; 17 g fat; 18 g carbohydrate; 15 g protein; 650 mg sodium (about 100 g).",
            ["potato chips"] = "Food Description: Thinly sliced potatoes fried (or baked) until crisp and then salted or flavored.\r\nIngredients: Potatoes, vegetable oil, salt. Flavored chips add seasonings that may include whey, milk, soy, wheat or MSG.\r\nDietary Restrictions: Plain chips are usually vegan and gluten-free, but flavored versions may contain milk, soy or wheat. High in sodium and fat.\r\nFood Safety Notice: Store in a sealed bag in a cool, dry place. Discard if stale, rancid-smelling or past the date. Small chips can be a choking hazard for young children.\r\nNutritional Information: About 150 kcal; 10 g fat; 15 g carbohydrate; 2 g protein; 170 mg sodium (1 oz, about 15 chips).",
            ["pretzels"] = "Food Description: Baked, knotted dough with a chewy interior and salted crust, either soft or hard and crunchy.\r\nIngredients: Wheat flour, yeast, water, coarse salt, baking soda or a lye bath, malt, sometimes butter.\r\nDietary Restrictions: Contains wheat and gluten. Some soft pretzels contain milk (butter). High in sodium.\r\nFood Safety Notice: Hard pretzels are shelf-stable when kept dry. Refrigerate soft pretzels served with cheese dip. Food-grade lye used in traditional baking is dangerous and must be handled only by trained people.\r\nNutritional Information: About 340 kcal; 3 g fat; 70 g carbohydrate; 9 g protein; 900 mg sodium (1 medium soft pretzel).",
            ["bottled water"] = "Food Description: Plain drinking water packaged in a sealed bottle for convenient hydration.\r\nIngredients: Purified or spring water.\r\nDietary Restrictions: Generally suitable for all diets and calorie-free.\r\nFood Safety Notice: Store in a cool place away from direct sunlight. Discard bottles that are damaged or past their recommended date.\r\nNutritional Information: 0 kcal; 0 g fat; 0 g carbohydrate; 0 g protein; 0 mg sodium.",
            ["coca cola"] = "Food Description: A chilled carbonated cola soft drink with a sweet, familiar flavor.\r\nIngredients: Carbonated water, sugar or sweetener, caramel color, caffeine, phosphoric acid and natural flavorings.\r\nDietary Restrictions: Contains caffeine and may contain sugar or artificial sweeteners. Not suitable as a regular hydration drink for people limiting sugar or caffeine.\r\nFood Safety Notice: Refrigerate after opening and consume promptly. Keep sealed until served.\r\nNutritional Information: About 140 kcal; 0 g fat; 39 g carbohydrate; 0 g protein; 45 mg sodium (one 12 oz serving).",
            ["coffee"] = "Food Description: A hot brewed drink made from roasted ground coffee beans.\r\nIngredients: Coffee beans and water; sugar or milk may be added.\r\nDietary Restrictions: Contains caffeine. Milk and sugar are optional and may affect dietary restrictions.\r\nFood Safety Notice: Serve at a safe drinking temperature and allow very hot coffee to cool before drinking. Refrigerate brewed coffee and discard after the safe holding period.\r\nNutritional Information: About 2 kcal; 0 g fat; 0 g carbohydrate; 0 g protein; 5 mg sodium (1 cup, black).",
            ["hot chocolate"] = "Food Description: A warm drink made from cocoa or chocolate melted or mixed into milk or water.\r\nIngredients: Milk or water, cocoa or chocolate, sugar. Optional whipped cream or flavorings.\r\nDietary Restrictions: Contains milk and often sugar. May contain soy or additives from chocolate.\r\nFood Safety Notice: Heat thoroughly and allow it to cool to a safe drinking temperature. Keep leftovers refrigerated and reheat promptly.\r\nNutritional Information: About 190 kcal; 6 g fat; 30 g carbohydrate; 8 g protein; 150 mg sodium (1 cup).",
            ["iced tea"] = "Food Description: Chilled brewed tea served over ice, sweetened or unsweetened.\r\nIngredients: Tea, water, ice and optional sugar or lemon.\r\nDietary Restrictions: Contains caffeine unless decaffeinated. Sweetened versions contain sugar.\r\nFood Safety Notice: Keep iced tea refrigerated and do not hold it at room temperature for more than 2 hours.\r\nNutritional Information: About 90 kcal; 0 g fat; 22 g carbohydrate; 0 g protein; 10 mg sodium (1 cup, sweetened).",
            ["lemonade"] = "Food Description: A chilled sweet-tart drink made from lemon juice, water and sugar.\r\nIngredients: Lemon juice, water and sugar; ice and optional mint may be added.\r\nDietary Restrictions: Contains sugar and may contain citrus. Usually dairy-free and gluten-free.\r\nFood Safety Notice: Refrigerate promptly and do not leave at room temperature for more than 2 hours.\r\nNutritional Information: About 120 kcal; 0 g fat; 31 g carbohydrate; 0 g protein; 10 mg sodium (1 cup).",
            ["milk"] = "Food Description: Fresh cow's milk served chilled.\r\nIngredients: Pasteurized cow's milk.\r\nDietary Restrictions: Contains milk and lactose. Not suitable for people with milk allergy or lactose intolerance without an appropriate alternative.\r\nFood Safety Notice: Keep refrigerated at 40°F (4°C) or colder. Discard after the use-by date or if it smells or tastes sour.\r\nNutritional Information: About 150 kcal; 8 g fat; 12 g carbohydrate; 8 g protein; 105 mg sodium (1 cup, whole milk)."
        };

        public static string GetFoodDescription(string foodName)
        {
            return foodDescriptions.TryGetValue(foodName, out string? description)
                ? description
                : $"{foodName} from the cafeteria menu.";
        }

        public static (string Description, string Ingredients, string Nutrition) GetFoodDetails(string foodName)
        {
            string text = GetFoodDescription(foodName);
            return (
                GetSection(text, "Food Description:", "Ingredients:"),
                GetSection(text, "Ingredients:", "Dietary Restrictions:"),
                GetSection(text, "Nutritional Information:", null));
        }

        private static string GetSection(string text, string startMarker, string? endMarker)
        {
            int start = text.IndexOf(startMarker, StringComparison.OrdinalIgnoreCase);
            if (start < 0)
            {
                return string.Empty;
            }

            start += startMarker.Length;
            int end = endMarker == null
                ? text.Length
                : text.IndexOf(endMarker, start, StringComparison.OrdinalIgnoreCase);

            return (end < 0 ? text[start..] : text[start..end]).Trim();
        }

        private const int FoodsPerPage = 6;
        private string[] currentFoodImagePaths = Array.Empty<string>();
        private int currentPageIndex;
        private readonly dashboard? dashboardForm;

        public DinnerSuggestionForm() : this(null)
        {
        }

        public DinnerSuggestionForm(dashboard? dashboardForm)
        {
            InitializeComponent();
            CapsuleButtonStyle.Apply(backButton, Color.Black);
            this.dashboardForm = dashboardForm;
            WindowState = FormWindowState.Maximized;

            foreach (PictureBox pictureBox in new[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5, pictureBox6 })
            {
                pictureBox.Cursor = Cursors.Hand;
                pictureBox.Click += FoodPicture_Click;
            }
        }

        private void DinnerSuggestionForm_Load(object sender, EventArgs e)
        {

        }

        private void Minimizedlbl2_Click(object sender, EventArgs e)
        {
            WindowControlActions.Minimize(this);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            ReturnToDashboard();
        }

        private void ReturnToDashboard()
        {
            if (dashboardForm != null)
            {
                dashboardForm.Show();
                dashboardForm.Activate();
            }

            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            WindowControlActions.ToggleMaximize(this);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Breakfastbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("breakfast");
        }

        private void lunchfoodsbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("lunch foods");
        }

        private void Dinnerfoodsbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("dinner foods");
        }

        private void Dessertbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("dessert");
        }

        private void Beveragesbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("beverages");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory(null);
        }

        private void ShowFoodsFromCategory(string? categoryFolder)
        {
            string? categoryName = categoryFolder switch
            {
                "breakfast" => "Breakfast",
                "lunch foods" => "Lunch",
                "dinner foods" => "Dinner",
                "dessert" => "Desserts",
                "beverages" => "Beverages",
                _ => null
            };

            List<FoodRecord> foods = CafeteriaDatabase.GetFoods(categoryName);
            string[] imagePaths = foods
                .Select(food => Path.Combine(
                    AppContext.BaseDirectory,
                    food.ImagePath.Replace('/', Path.DirectorySeparatorChar)))
                .Where(File.Exists)
                .OrderBy(path => GetFoodName(path), StringComparer.CurrentCultureIgnoreCase)
                .ToArray();

            if (imagePaths.Length == 0)
            {
                MessageBox.Show(this, "No food images were found in the selected category.", "Images unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentFoodImagePaths = imagePaths;
            currentPageIndex = 0;
            DisplayCurrentFoodPage();
        }

        private void Prev_Click(object? sender, EventArgs e)
        {
            if (currentPageIndex >= FoodsPerPage)
            {
                currentPageIndex -= FoodsPerPage;
                DisplayCurrentFoodPage();
            }
        }

        private void Next_Click(object? sender, EventArgs e)
        {
            if (currentPageIndex + FoodsPerPage < currentFoodImagePaths.Length)
            {
                currentPageIndex += FoodsPerPage;
                DisplayCurrentFoodPage();
            }
        }

        private void DisplayCurrentFoodPage()
        {
            PictureBox[] pictureBoxes = { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5, pictureBox6 };
            Label[] foodLabels = { food1, food2, food3, food4, food5, food6 };

            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                int foodIndex = currentPageIndex + i;
                Image? previousImage = pictureBoxes[i].Image;
                pictureBoxes[i].Image = null;
                previousImage?.Dispose();

                bool hasFood = foodIndex < currentFoodImagePaths.Length;
                pictureBoxes[i].Visible = hasFood;
                foodLabels[i].Visible = hasFood;
                pictureBoxes[i].Tag = null;
                foodLabels[i].Text = string.Empty;

                if (!hasFood)
                {
                    continue;
                }

                string imagePath = currentFoodImagePaths[foodIndex];
                using Image image = Image.FromFile(imagePath);
                pictureBoxes[i].Image = new Bitmap(image);
                pictureBoxes[i].SizeMode = PictureBoxSizeMode.Zoom;
                pictureBoxes[i].Tag = imagePath;
                foodLabels[i].Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(GetFoodName(imagePath));
            }

            Description.Text = "Click a food picture to view its description.";
            Prev.Enabled = currentPageIndex > 0;
            Next.Enabled = currentPageIndex + FoodsPerPage < currentFoodImagePaths.Length;
        }

        private static string GetFoodName(string imagePath)
        {
            return Path.GetFileNameWithoutExtension(imagePath)
                .Replace("scarambled eggs", "scrambled eggs", StringComparison.OrdinalIgnoreCase);
        }

        private void FoodPicture_Click(object? sender, EventArgs e)
        {
            if (sender is not PictureBox { Tag: string imagePath })
            {
                return;
            }

            string foodName = Path.GetFileNameWithoutExtension(imagePath);
            Description.Text = GetFoodDescription(foodName);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void food5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
