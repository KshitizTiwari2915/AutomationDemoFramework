Feature: Login functionality

  Scenario: Valid login 1
    Given I enter valid username
    And I enter valid password
    When I click login button
    Then I should see success message

  Scenario: Valid login 2
    Given I enter valid username
    And I enter valid password
    When I click login button
    Then I should see success message