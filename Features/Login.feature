Feature: Login
    As a store user
    I want to sign in
    So that I can browse and buy products

Scenario: A standard user can sign in
    Given the login page is open
    When I sign in as "standard_user" with password "secret_sauce"
    Then the products page is displayed

Scenario: Signing in with an invalid password shows an error
    Given the login page is open
    When I attempt to sign in as "standard_user" with password "wrong_password"
    Then the login error message reads "Epic sadface: Username and password do not match any user in this service"
