We are Group Getting That Bread from IM03 (Sarah Kuah and Sun Shuqi).

Our ASG1 is based on Ya Kun Kaya Toast, a Singapore Heritage Brand. We have gamified the process of collecting coupon for ordering and checking out, thus we have made an Augmented Reality (AR) Mobile Application (ITD) that showcases the 3D version of our menu selections before getting directed to our website. The website (DDA) is an important extension of our application as we have images of our menu selection already done up for customers to click, expand and scan using the app. The website is also where customers are able to add or remove food from cart.

**DOCUMENTED GAME FLOW:**
1. App: Sign Up/Sign In page (website link at the top to direct to menu)
2. Website: Sign In/Sign Up section (Coupon Status section appearing to show "Not Claimed Yet")
3. App: Start page (Welcome, Order Served, Coupon Status)
4. App & Website: Scan and Serve Orders 1 to 5 (the served amount will update accordingly)
    - use website for the food images by clicking the images and expanding them up
    - use app for scanning
5. App: Collect Coupon on Website Notice page (just in case: website link mentioned)
6. **OPTIONAL** App: Press Sign Out button to go back to Sign Up/Sign In page 
7. Website: Coupon Status section updated to "Coupon Claimed" (press Refresh Status button if not updated)
8. Website: click the images to expand but this time to order by adding to cart or remove (the plus and minus signs are to change quantity)
9. **OPTIONAL** Website: can remove the selected quantity or lesser than the selected quantity right then at the expanded image section
10. Website: Added to Cart section will update accordingly

**SPECIAL CASES & DETAILS:**
1. App's Coupon Claimed Notice page
    - this page will only appear in the case that the coupon has already been claimed, through the website, by the same account
    - there is no reason for this page to appear otherwise

2. Website's Coupon Status section
    - this section will only appear once customer has signed in to their account
    - by signing out, the section will disappear again
    - if data connection is interrupted, the status will be "Checking..." instead of "Not Yet Claimed" or "Coupon Claimed"

**APPLICATION CATERING FOR:** Ya Kun customers who are ordering food and want 10% coupon discount to save their money (relating back to "Engaging Consumers with a SIngapore Heritage Brand")

**PLATFORMS/HARDWARE REQUIRED TO RUN APPLICATION:**
- (mainly) Android phone

----------

**ORIGINAL RESEARCH DOCUMENT (*draft*):** https://canva.link/96lhy4huzw47dk3

**DISPLAYED CONTENT:** Ya Kun breakfast menu
1. https://app.yakun.com/tea-c.html
2. https://app.yakun.com/coffee-o.html
3. https://app.yakun.com/soft-boiled-eggs.html
4. https://app.yakun.com/cheezy-french-toast-with-kaya.html
5. https://app.yakun.com/kaya-toast-with-butter.html

**LIMITATIONS OR BUGS:**
- Originally had security rules that were not secured on Firebase console's Realtime Database which got solved
- The 3D model assets taken from Unity Asset Store for our ASG1 Checkpoint example were too big and then once we had our own 3D model assets done, the models themselves became too small during AR scanning
- Did not do up the checkout page
- Our Kopi O and Teh C 3D model assets got overlapped and glitched, during our AR scanning, as their only difference was the colour of their drinks while the rest remained the same (cup, spoon, plate)

**3D MODEL ASSETS CREDITS:** Done by Shuqi

**TEXTURES/EXTERNAL CREDITS:**
1. https://i.pinimg.com/736x/1f/e6/c6/1fe6c62e423fb04a1c6f004e6a86dd64.jpg
2. https://i.pinimg.com/736x/51/cf/8b/51cf8baecf87a7615dedde5e8ad0e8c1.jpg
3. https://i.pinimg.com/736x/63/19/f2/6319f2a527b7c910bb2023746a99413a.jpg
4. https://i.pinimg.com/1200x/a4/28/d1/a428d1c452c25f6edaefb5943586660b.jpg
5. https://i.pinimg.com/1200x/91/fe/d7/91fed7e5a1ce1c22b8b2ca2fb3048bf6.jpg
6. https://chatgpt.com/share/6afeb5ce-f590-83ec-bfbc-53694ae37258
    
**OTHER CREDITS/REFERENCES:**
1. https://upload.wikimedia.org/wikipedia/en/5/5f/YaKunLogo.png?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original
2. https://www.facebook.com/kaffeandtoast/posts/if-breakfast-had-a-colour-palette-this-would-be-it-teh-tarik-in-warm-amber-soft/1584211367038351/

*(Our code was done using CA practices as a foundation and eventually the assistance of Generative AI)*