# ShopSmart Morocco

ShopSmart is an ASP.NET Core MVC marketplace prototype styled from the supplied Google Stitch screens and design system.

## Run locally

1. Install the .NET SDK required by `ShopSmart.csproj` (`net10.0`).
2. Open `ShopSmart.csproj` in Visual Studio.
3. Restore NuGet packages, set ShopSmart as the startup project if prompted, then press **F5**.
4. Open the local URL shown in Visual Studio's console.

## Demo catalogue

The app starts with a curated sample of 120 products: 40 each for Atlas Tech Store, Casa Home Appliances and Rabat Digital Hub (with a hard cap of 300). The catalogue excludes unrelated general merchandise and is stored locally in `Data/catalog.json`. Product photos are links to Amazon's image CDN, so an internet connection is needed to display them. A local placeholder is shown if an image link is unavailable.

The imported sample comes from electronics, appliance, office-electronics and mobile-accessory product metadata in the UCSD/McAuley Lab **Amazon Reviews 2023** dataset. It is organized into audio/headphones, cables/connectivity, cameras/security, computers, home appliances, mobile accessories and office electronics. Prices originally recorded in USD are converted using a fixed demo estimate of 10 MAD per USD; they are illustrative, not current prices or a live exchange rate. Promotional prices are also illustrative. Imported records are demo catalogue entries, not verified Moroccan inventory or seller accounts. Review-user IDs and customer accounts are not imported.

Dataset source: <https://cseweb.ucsd.edu/~jmcauley/datasets.html#amazon_reviews>  
Dataset documentation: <https://amazon-reviews-2023.github.io/>  
Citation: Hou et al., “Bridging Language and Items for Retrieval and Recommendation,” 2024.

## Prototype limitations

- Products, cart, orders and seller requests are kept in memory or a local JSON seed; changes reset when the application restarts.
- Authentication, persistent user accounts, database storage and real payment processing are not configured.
- The catalog shows 24 products per page and contains no more than 300 products.
- Google Fonts, Tailwind CDN and the product image URLs require internet access.
